
using Hangfire;

using MediatR;

using Microsoft.Extensions.Logging;

using WC.Scheduler.ERP;

namespace WC.Scheduler.JobHost
{
    class AutoArchiveJob
    {
        private readonly IMediator _mediator;
        private readonly ILogger<AutoArchiveJob> _logger;

        public AutoArchiveJob(IMediator mediator, ILogger<AutoArchiveJob> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Queue("autoarchive")]
        [AutomaticRetry(Attempts = 0)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Auto Close...");

            await _mediator.Send(new SyncAutoArchiveCommand(), cancellationToken);

            _logger.LogInformation("Auto Close job completed successfully.");
        }
    }


}
