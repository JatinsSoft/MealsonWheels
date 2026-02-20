using Hangfire;

using MediatR;

using Microsoft.Extensions.Logging;

using WC.Scheduler.ERP;

namespace WC.Scheduler.JobHost
{
    public class JobSyncFailure
    {
        private readonly IMediator _mediator;
        private readonly ILogger<JobSyncFailure> _logger;

        public JobSyncFailure(IMediator mediator, ILogger<JobSyncFailure> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Queue("jobsyncfailure")]
        [AutomaticRetry(Attempts = 0)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Job Sync Failure...");

            await _mediator.Send(new JobSyncFailureCommand(), cancellationToken);

            _logger.LogInformation("Job Sync Failure job completed successfully.");
        }
    }
}




