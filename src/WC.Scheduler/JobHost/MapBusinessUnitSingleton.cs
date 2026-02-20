
using Hangfire;

using MediatR;

using Microsoft.Extensions.Logging;

using WC.Scheduler.ERP;

namespace WC.Scheduler.JobHost
{
    class MapBusinessUnitSingleton
    {
        private readonly IMediator _mediator;
        private readonly ILogger<JobSyncJob> _logger;

        public MapBusinessUnitSingleton(IMediator mediator, ILogger<JobSyncJob> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [Queue("onetime")]
        [AutomaticRetry(Attempts = 2)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Business Unit Mapping...");

            await _mediator.Send(new GetBusinessUnitsWithEmails(), cancellationToken);

            _logger.LogInformation("Business Unit Mapping job completed successfully.");
        }
    }


}
