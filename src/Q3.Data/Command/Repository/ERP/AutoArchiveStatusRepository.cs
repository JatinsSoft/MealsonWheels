using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Shared.Enums;

namespace WC.Data.Command.Repository.ERP
{
    public class AutoArchiveStatusRepository : IAutoArchiveStatusRepository
    {
        private readonly WcEdmsCommandContext _context;
        private ILogger<AutoArchiveStatusRepository> _logger;

        public AutoArchiveStatusRepository(WcEdmsCommandContext context, ILogger<AutoArchiveStatusRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<(bool IsSuccess, string EmailBody)> AutoArchiveStatus(int archiveHours, String systemUser, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Started Updating Close Status to Archive.... ");
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            string emailBody = string.Empty;

            try
            {
                var sinceLastHours = DateTime.Now.AddHours(-archiveHours);
                var systemUserId = await _context.Users.Where(u => u.Email == systemUser).Select(u => u.UserId).FirstOrDefaultAsync();

                var jobIdsToArchive = await _context.JobStatusHistoryAuditLogs
                .Where(x => x.JobStatusId == (int)JobStatusEnums.Close)
                .GroupBy(x => x.JobId)
                .Select(g => new
                {
                    JobId = g.Key,
                    LastCloseTimestamp = g.Max(x => x.Timestamp)
                })
                .Where(x => x.LastCloseTimestamp <= sinceLastHours)
                .Select(x => x.JobId)
                .ToListAsync(cancellationToken);

                if (!jobIdsToArchive.Any())
                {
                    _logger.LogInformation("No Jobs Ids Matched for last {ArchiveHours} duration having status closed", archiveHours);
                    return (true, string.Empty);
                }

                var jobsToArchive = await _context.Jobs
                    .Where(j => jobIdsToArchive.Contains(j.JobId) && j.Status == (int)JobStatusEnums.Close)
                    .ToListAsync(cancellationToken);

                if (!jobsToArchive.Any())
                {
                    _logger.LogWarning("Either No Jobs has already updated status or No records found  in Jobs Table");
                    return (false, string.Empty);
                }

                foreach (var job in jobsToArchive)
                {
                    _logger.LogInformation("Archiving JobId: {JobId}", job.JobId);

                    job.Status = (int)JobStatusEnums.Archive;
                    job.UpdatedAt = DateTime.Now;

                    try
                    {
                        var auditLog = new JobStatusHistoryAuditLog
                        {
                            JobId = job.JobId,
                            JobStatusId = job.Status,
                            PerformedByUserId = systemUserId,
                            RoleId = (int)Roles.Administrator,
                            Timestamp = DateTime.Now,
                            Remark = $"Job updated on {DateTime.Now} by AutoArchiveJob."
                        };
                        _context.Jobs.Update(job);
                        _context.JobStatusHistoryAuditLogs.Add(auditLog);
                    }
                    catch (Exception ex)
                    {
                        emailBody += $"Job - {job.ErpJobId} : Failed to update status to Archive<br/>";
                        _logger.LogError(ex, "Failed to create audit log for JobId: {JobId}", job.JobId);
                        continue;
                    }
                }

                var affectedRows = await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return (affectedRows > 0, emailBody);
            }
            catch (Exception eax)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(eax, "Failed to Update the Jobs Status to archive");
                return (false, emailBody);
            }
        }

    }
}
