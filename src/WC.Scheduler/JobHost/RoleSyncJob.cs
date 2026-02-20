
using Hangfire;

using MediatR;

using Microsoft.Extensions.Logging;

using WC.Scheduler.ERP;

namespace WC.Scheduler.JobHost
{
    class RoleSyncJob
    {
        private readonly IMediator _mediator;
        private readonly ILogger<JobSyncJob> _logger;

        public RoleSyncJob(IMediator mediator, ILogger<JobSyncJob> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Queue("rolesync")]
        [AutomaticRetry(Attempts = 0)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Role Sync...");

            await _mediator.Send(new SyncJobRoleAccessCommand(), cancellationToken);

            _logger.LogInformation("Role Sync job completed successfully.");
        }
    }


}
