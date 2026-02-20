using Hangfire;
using MediatR;
using Microsoft.Extensions.Logging;
using WC.Scheduler.ERP;

namespace WC.Scheduler.JobHost
{
    public class JobSyncJob
    {
        private readonly IMediator _mediator;
        private readonly ILogger<JobSyncJob> _logger;

        public JobSyncJob(IMediator mediator, ILogger<JobSyncJob> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Queue("job-sync")]
        [AutomaticRetry(Attempts = 2)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting ERP Job sync job...");
            try
            {
                await _mediator.Send(new SyncJobCommand(), cancellationToken);
            }
            catch (Exception exp)
            {
                _logger.LogInformation(exp, "Error while processing ERP Sync Job");
            }
            _logger.LogInformation("Job sync job completed successfully.");
        }
    }

}
