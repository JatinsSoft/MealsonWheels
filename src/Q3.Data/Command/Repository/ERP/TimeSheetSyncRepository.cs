using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WC.Data.Command.Dto;
using WC.Data.Command.EFContext;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Shared.Enums;

namespace WC.Data.Command.Repository.ERP
{
    public class TimeSheetSyncRepository : ITimeSheetSyncRepository
    {
        private readonly ILogger<TimeSheetSyncRepository> _logger;
        private readonly WcEdmsCommandContext _context;

        public TimeSheetSyncRepository(ILogger<TimeSheetSyncRepository> logger, WcEdmsCommandContext commandContext)
        {
            _logger = logger;
            _context = commandContext;
        }

        public async Task<(bool TimeSheetResponse, string EmailBody)> UpsertJobEmployeeTimeSheetAsync(List<JobEmployeeTimeSheetDto> timesheetJobsList, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Upsert of Job Employee Timesheets...");
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            string emailBody = string.Empty;
            try
            {
                var now = DateTime.Now;

                var allEmployees = await _context.Users.ToListAsync(cancellationToken);

                var allJobs = await (_context.Jobs
                    .ToListAsync(cancellationToken));
                var allExistingTimesheets = await _context.JobEmployeeTimesheetDetails.ToListAsync(cancellationToken);

                _logger.LogInformation("Fetched {JobCount} Jobs and {TimesheetCount} existing Timesheets from DB.", allJobs.Count, allExistingTimesheets.Count);
                foreach (var apiJob in timesheetJobsList)
                {
                    if (!apiJob.Found)
                    {
                        _logger.LogWarning("Skipping Job {JobId}: Not Job Data Found in ERP, Found false", apiJob.JobId);
                        continue;
                    }

                    var job = allJobs.FirstOrDefault(j => j.ErpJobId == apiJob.JobId);

                    if(string.IsNullOrEmpty(apiJob.JobId))
                    {
                        emailBody += "Job ID received from ERP was empty or null, Please review the JobId in ERP system";
                        _context.TimeSheetSyncLogs.Add(new Entities.TimeSheetSyncLog
                        {
                            JobId = apiJob.JobId,
                            FailureReason = "Job ID received from ERP was empty or null, Please review the JobId in ERP system.",
                            TimeStamp = DateTime.Now
                        });
                    }

                    if (job == null)
                    {
                        emailBody += $"ERP provided a Job ID  {apiJob.JobId} that has not yet been synced into the system. Role Sync cannot proceed until Job Sync is completed.";

                        _context.TimeSheetSyncLogs.Add(new Entities.TimeSheetSyncLog
                        {
                            JobId = apiJob.JobId,
                            FailureReason = "ERP provided a Job ID that has not yet been synced into the system.Role Sync cannot proceed until Job Sync is completed.",
                            TimeStamp = DateTime.Now
                        });
                        continue;
                    }
                      

                    var allErpIds = apiJob.GetAllEmployeeIds();

                    _logger.LogInformation("Processing Job {JobCode}: Found {EmployeeCount} Employee IDs in Timesheet data.",
                       apiJob.JobId, allErpIds.Count);

                    var validEmployeeIds = allEmployees.Where(u => allErpIds.Contains(u.EmployeeId!) && u.IsActive == true)
                    .Select(u => u.EmployeeId!)
                    .ToList();

                    _logger.LogInformation("Job {JobCode}: {ValidCount} valid Employee IDs found in system.",
                       apiJob.JobId, validEmployeeIds.Count);

                    var missing = allErpIds.Except(validEmployeeIds).ToList();

                    if (missing.Any())
                    {
                        _logger.LogInformation("Skipping Job {JobCode}: Missing Employees → {Missing}", apiJob.JobId, string.Join(", ", missing));
                        emailBody += $"ERP provided Employee ID {string.Join(", ", missing)}, however, this employee record has not been synced into the system. Role Sync cannot be processed until Employee Sync is completed.";

                        _context.TimeSheetSyncLogs.Add(new Entities.TimeSheetSyncLog
                        {
                            JobId = apiJob.JobId,
                            FailureReason = $"ERP provided Employee ID {string.Join(", ", missing)}, however, this employee record has not been synced into the system. Role Sync cannot be processed until Employee Sync is completed.",
                            TimeStamp = DateTime.Now
                        });

                        continue;
                    }

                    var userLookup = allEmployees.Where(u => validEmployeeIds.Contains(u.EmployeeId!)).ToDictionary(u => u.EmployeeId!, u => u.UserId);

                    _logger.LogInformation("Job {JobId}: Created User Lookup for {UserCount} users.",
                      apiJob.JobId, userLookup.Count);

                    var incoming = new List<TimeSheetDto>();

                    GetTimeSheetData(apiJob, userLookup, incoming, ref emailBody);

                    var existingRows = allExistingTimesheets.Where(t => t.JobId == job.JobId).ToList();

                    _logger.LogInformation("Job {JobId}: Found {ExistingCount} existing Timesheet records in DB.",
                      apiJob.JobId, existingRows.Count);

                    foreach (var inc in incoming)
                    {
                        var existing = existingRows
                            .FirstOrDefault(x => x.JobId == job.JobId
                                              && x.UserId == inc.UserId
                                              && x.RoleId == inc.RoleId);

                        if (existing == null)
                        {
                            try
                            {
                                _context.JobEmployeeTimesheetDetails.Add(new Entities.JobEmployeeTimesheetDetails
                                {
                                    JobId = job.JobId,
                                    UserId = inc.UserId,
                                    RoleId = inc.RoleId,
                                    ActualHours = inc.ActualHours,
                                    CreatedAt = DateTime.Now
                                });
                            }
                            catch (Exception ex)
                            {
                                _logger.LogInformation(
                               "Cannot Insert into Timesheet → Job:{JobCode}, User:{UserId}, Role:{Role}, Hours:{Hours}",
                               apiJob.JobId, inc.UserId, inc.RoleId, inc.ActualHours);
                                emailBody += $"Job {job.JobId} : Cannot Insert Job.";

                                _context.TimeSheetSyncLogs.Add(new Entities.TimeSheetSyncLog
                                {
                                    JobId = apiJob.JobId,
                                    FailureReason = $"Database insertion Failure",
                                    Exception = ex.Message,
                                    TimeStamp = DateTime.Now
                                });


                                continue;
                            }

                            _logger.LogInformation(
                                "Inserted Timesheet → Job:{JobCode}, User:{UserId}, Role:{Role}, Hours:{Hours}",
                                apiJob.JobId, inc.UserId, inc.RoleId, inc.ActualHours);
                        }
                        else
                        {
                            existing.ActualHours = inc.ActualHours;
                            existing.UpdatedAt = DateTime.Now;

                            _logger.LogInformation(
                                "Updated Timesheet → Job:{JobCode}, User:{UserId}, Role:{Role}, Hours:{Hours}",
                                apiJob.JobId, inc.UserId, inc.RoleId, inc.ActualHours);
                        }
                    }

                    try
                    {
                        job.ActualHours = apiJob.ActualHours;
                        job.BudgetedHours = apiJob.BudgetedHours;
                        job.InterimBilling = apiJob.InterimBilling;
                        job.FinalBilling = apiJob.FinalBilling;
                        job.UpdatedAt = now;
                        _context.Jobs.Update(job);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogInformation($"Error While Updaeting Job - {apiJob.JobId}");
                        emailBody += $"Job - {apiJob.JobId}: Error While Updating Job Details";

                        _context.TimeSheetSyncLogs.Add(new Entities.TimeSheetSyncLog
                        {
                            JobId = apiJob.JobId,
                            FailureReason = $"Database Updation Failure",
                            Exception = ex.Message,
                            TimeStamp = DateTime.Now
                        });
                        continue;
                        
                    }
                }
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Upsert of Job Employee Timesheets completed successfully.");

                await transaction.CommitAsync(cancellationToken);
               
                return (true, emailBody);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error synchronizing Job Employee Timesheets: {Message}", ex.Message);

                _context.TimeSheetSyncLogs.Add(new Entities.TimeSheetSyncLog
                {
                    JobId = "",
                    FailureReason = "A N/w or Database Failure While Inserting or Updating",
                    Exception = ex.Message,
                    TimeStamp = DateTime.Now
                });
                return (false,string.Empty);
            }

        }

        private void GetTimeSheetData(JobEmployeeTimeSheetDto apiJob, Dictionary<string, int> userLookup, List<TimeSheetDto> incoming, ref string emailBody)
        {
            try
            {
                if (apiJob.EP != null)
                    incoming.AddRange(apiJob.EP
                        .Where(x => userLookup.ContainsKey(x.EmployeeID))
                        .Select(x => new TimeSheetDto
                        {
                            RoleId = (int)Roles.EngagementPartner,
                            UserId = userLookup[x.EmployeeID],
                            ActualHours = x.ActualHours
                        }));


                if (apiJob.EL != null)
                    incoming.AddRange(apiJob.EL
                        .Where(x => userLookup.ContainsKey(x.EmployeeID))
                        .Select(x => new TimeSheetDto
                        {
                            RoleId = (int)Roles.EngagementLeader,
                            UserId = userLookup[x.EmployeeID],
                            ActualHours = x.ActualHours
                        }));


                if (apiJob.EQR != null)
                    incoming.AddRange(apiJob.EQR
                        .Where(x => userLookup.ContainsKey(x.EmployeeID))
                        .Select(x => new TimeSheetDto
                        {
                            RoleId = (int)Roles.EngagementQualityReviewer,
                            UserId = userLookup[x.EmployeeID],
                            ActualHours = x.ActualHours
                        }));


                if (apiJob.ET != null)
                    incoming.AddRange(apiJob.ET
                        .Where(x => userLookup.ContainsKey(x.EmployeeID))
                        .Select(x => new TimeSheetDto
                        {
                            RoleId = (int)Roles.EngagementTeam,
                            UserId = userLookup[x.EmployeeID],
                            ActualHours = x.ActualHours
                        }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erorr While Getting TimeSheet Data");
                emailBody += $"Job - {apiJob.JobId}: Error While Processing TimeSheet Actual Hours";    
                throw;
            }

        }
    }
}
    


