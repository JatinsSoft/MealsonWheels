using Hangfire;
using MediatR;
using Microsoft.Extensions.Logging;
using WC.Scheduler.ERP;

namespace WC.Scheduler.JobHost
{
    public class EmployeeSyncJob
    {
        private readonly IMediator _mediator;
        private readonly ILogger<EmployeeSyncJob> _logger;

        public EmployeeSyncJob(IMediator mediator, ILogger<EmployeeSyncJob> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        [Queue("employee-sync")]
        [AutomaticRetry(Attempts = 2)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting ERP Employee sync job...");

            await _mediator.Send(new SyncEmployeesCommand(), cancellationToken);

            _logger.LogInformation("Employee sync job completed successfully.");
        }
    }
}
