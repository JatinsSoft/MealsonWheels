using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository.ERP;

namespace WC.Data.Command.Repository.ERP
{
    public class EmployeeSyncRepository : IEmployeeSyncRepository
    {
        private readonly WcEdmsCommandContext _context;
        private readonly ILogger<EmployeeSyncRepository> _logger;

        public EmployeeSyncRepository(WcEdmsCommandContext context, ILogger<EmployeeSyncRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(bool IsResult, string EmailBody)> SynchronizeEmployeeAsync(List<User> ERPEmployees, CancellationToken cancellationToken)
        {
            string emailBody = string.Empty;
            const int batchSize = 10;
            try
            {
              
                if (ERPEmployees == null)
                {
                    _logger.LogWarning("Synchronization failed: ERPEmployees list is NULL.");
                    return (false, string.Empty);
                }

                if (!ERPEmployees.Any())
                {
                    _logger.LogWarning("Synchronization skipped: ERPEmployees list is EMPTY.");
                    return (false, string.Empty);
                }

                await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
               
                List<User> dbEmployees;
                try
                {
                    dbEmployees = await _context.Users.ToListAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to fetch existing employees from the database.");

                    return (false, string.Empty);
                }
                
                var newEmployees = ERPEmployees
                    .Where(erpEmp => erpEmp.IsActive && !dbEmployees.Any(dbEmp => dbEmp.EmployeeId == erpEmp.EmployeeId))
                    .ToList();

                
                if (newEmployees.Any())
                {
                    foreach(var batch in newEmployees.Chunk(batchSize))
                    {
                        foreach(var employee in batch)
                        {
                            try
                            {
                                await _context.Users.AddAsync(employee, cancellationToken);
                                await _context.SaveChangesAsync(cancellationToken);
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Failed to add new employee with EmployeeId: {EmployeeId}", employee.EmployeeId);
                                emailBody += $" Error adding EmployeeId {employee.EmployeeId}.<br/>";
                                await SaveEmployeeSyncFailure(employee.EmployeeId, "Due to N/W connection or Database error, cannot save employee data",cancellationToken);
                                continue;
                            }
                        }
                    }
                }

                var statusChangedEmployees = dbEmployees
                .Join(
                    ERPEmployees,
                    db => db.EmployeeId,
                    erp => erp.EmployeeId,
                    (db, erp) => new { Db = db, Erp = erp }
                )
                .Where(x => x.Db.IsActive != x.Erp.IsActive) // detects both transitions
                .ToList();
                foreach (var batch in statusChangedEmployees.Chunk(batchSize))
                {
                    foreach (var item in batch)
                    {
                        if (item.Db == null || item.Erp == null)
                        {
                            _logger.LogWarning("Skipped status update: Null reference encountered.");
                            emailBody += $" EmployeeId {item?.Db?.EmployeeId ?? item?.Erp?.EmployeeId}: Not Found.<br/>";
                            continue;
                        }

                        bool dbStatus = (bool)item.Db.IsActive;
                        bool erpStatus = (bool)item.Erp.IsActive;

                        // Log transitions clearly
                        if (!dbStatus && erpStatus)
                        {
                            _logger.LogInformation($"Employee {item.Db.EmployeeId}: DB=Inactive → ERP=Active. Updating to Active.");
                        }
                        else if (dbStatus && !erpStatus)
                        {
                            _logger.LogInformation($"Employee {item.Db.EmployeeId}: DB=Active → ERP=Inactive. Updating to Inactive.");
                        }


                        // Update DB status to match ERP
                        item.Db.IsActive = erpStatus;
                        item.Db.ModifiedOn = DateTime.UtcNow;
                        item.Db.ModifiedBy = 1;
                        _context.Entry(item.Db).State = EntityState.Modified;
                        try
                        {
                            await _context.SaveChangesAsync(cancellationToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to save changes to the database.");
                            emailBody += "Error while adding new employees.<br/>";
                            await SaveEmployeeSyncFailure(item.Db.EmployeeId, "Due to N/W connection or Database error, cannot update employee data", cancellationToken);
                            return (false, string.Empty);
                        }

                    }
                }

                

                try
                {
                    await transaction.CommitAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Transaction commit failed.");
                    return (false, string.Empty);
                }

                _logger.LogInformation(
                    $"Synchronization successful. " +
                    $"{newEmployees.Count} new employees added, {statusChangedEmployees.Count} employees updated."
                );

                return (true, emailBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while synchronizing employees.");
                return (false, string.Empty);
            }
        }

        public async Task<bool> SaveEmployeeSyncFailure(string employeeId, string failureReason, CancellationToken cancellationToken)
        {
            try
            {
                var failureLog = new Entities.EmployeeSyncFailure
                {
                   EmployeeId = employeeId,
                   FailureReason = failureReason,
                   TimeStamp = DateTime.Now
                };
                _context.EmployeeSyncFailures.Add(failureLog);
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Employee Sync Failure for EmployeeId: {EmployeeId}, FailureReason: {FailureReason}", employeeId, failureReason);
                return false;
            }
        }

    }
}
