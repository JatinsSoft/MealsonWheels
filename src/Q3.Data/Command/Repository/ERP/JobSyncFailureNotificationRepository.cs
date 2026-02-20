using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WC.Data.Command.Dto;
using WC.Data.Command.EFContext;
using WC.Data.Command.IRepository.ERP;


namespace WC.Data.Command.Repository.ERP
{
    public class JobSyncFailureNotificationRepository : IJobSyncFailureNotificationRepository
    {
        private readonly WcEdmsCommandContext _context;
        private ILogger<JobSyncFailureNotificationRepository> _logger;


        public JobSyncFailureNotificationRepository(WcEdmsCommandContext context, ILogger<JobSyncFailureNotificationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<JobSyncFailureDto> JobSyncFailureNotification(int actionDays, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Started Collection Failed Notification Stats....");

            var summaryDto = new JobSyncFailureDto();

            try
            {
                var startDate = DateTime.Now.Date.AddDays(-actionDays);
                var endDate = DateTime.Now.Date;

                var successJobIds = await _context.JobSyncSuccessLogs
                .Where(x => x.CreatedAt >= startDate && x.CreatedAt < endDate)
                    .GroupBy(x => x.JobId)
                    .Select(g => g
                        .OrderByDescending(x => x.DmsNumber != null)   // prefer rows WITH DmsNumber
                        .ThenByDescending(x => x.CreatedAt)            // then latest
                        .Select(x => new
                        {
                            x.JobId,
                            x.DmsNumber
                        })
                        .First())
                    .ToListAsync(cancellationToken);


                var failureLogs = await _context.JobSyncFailureLogs
                  .Where(x => x.CreatedAt >= startDate && x.CreatedAt < endDate)
                    .GroupBy(x => new
                    {
                        x.JobId,
                        x.JobCode
                    })
                    .Select(g => g
                        .OrderByDescending(x => x.CreatedAt)
                        .First())
                    .ToListAsync(cancellationToken);

                var oneDaysAgo = DateTime.Now.AddDays(-actionDays);

                var actionDms = await _context.AuditLogs
                    .Where(a => a.ActionTimeStamp >= oneDaysAgo)
                    .Join(
                        _context.Dmsrepositories,
                        audit => audit.JobId,
                        dms => dms.JobId,
                        (audit, dms) => dms.Dmsnumber
                    )
                    .Distinct()
                    .ToListAsync(cancellationToken);


                var employeeFailureLogs = await _context.EmployeeSyncFailures
                   .Where(x => x.TimeStamp >= startDate && x.TimeStamp < endDate)
                   .GroupBy(x => new
                   {
                       x.EmployeeId,
                       x.FailureReason,
                       x.TimeStamp
                   })
                   .Select(g => g
                       .OrderByDescending(x => x.TimeStamp)
                       .First())
                   .ToListAsync(cancellationToken);

                summaryDto.TotalJobsScanned = successJobIds.Count + failureLogs.Count;

                summaryDto.JobsSuccededCount = successJobIds.Count;
                summaryDto.TotalJobsFailedCount = failureLogs.Count;

                summaryDto.FailedJobsDetails = failureLogs.Select(failure => new JobSyncFailureDetailDto
                {
                    JobId = failure.JobId,
                    JobCode = failure.JobCode,
                    Reason = failure.Reason,
                    CreatedAt = failure.CreatedAt
                }).ToList();

                summaryDto.SuccessJobsDetails = successJobIds.Select(success => new JobSyncSuccessDetailDto
                {
                    JobId = success.JobId,
                    DmsNumber = success.DmsNumber
                }).ToList();

                summaryDto.ActionDmsNumbers = actionDms;

                summaryDto.EmployeeFailureDetails = employeeFailureLogs.Select(empFailure => new EmployeeSyncFailureDto
                {
                    EmployeeId = empFailure.EmployeeId,
                    FailureReason = empFailure.FailureReason,
                    TimeStamp = empFailure.TimeStamp
                }).ToList();

                var sql = SqlQueries.Queries.GetHangfireStats;
                    
                var result = await _context
                    .Set<Entities.ApiExecutionSummary>()
                    .FromSqlRaw(sql)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);

                summaryDto.ApiExecutionSummary = result.Select(r => new ApiExecutionSummary
                {
                    JobName = r.JobName,
                    StartTime = r.StartTime,
                    EndTime = r.EndTime,
                    Status = r.Status
                }).ToList();

                _logger.LogInformation("Completed Collection Failed Notification Stats....");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while collecting Job Sync Failure Notification stats.");
            }

            return summaryDto;
        }
    }
}
