using Hangfire;
using MediatR;
using Microsoft.Extensions.Logging;
using WC.Scheduler.ERP;
using WC.Scheduler.Orchestrator.TimeSheet;

namespace WC.Scheduler.JobHost
{
    public class JobEmployeeTimeSheet
    {
        private readonly IMediator _mediator;
        private readonly ILogger<JobEmployeeTimeSheet> _logger;
        private readonly IJobTimeSheetSchedular _timeSheetSchedular;

        public JobEmployeeTimeSheet(IMediator mediator, ILogger<JobEmployeeTimeSheet> logger, IJobTimeSheetSchedular timeSheetSchedular)
        {
            _mediator = mediator;
            _logger = logger;
            _timeSheetSchedular = timeSheetSchedular;
        }
        [Queue("timesheet")]
        [AutomaticRetry(Attempts = 2)]
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting ERP TimeSheet job...");

            await _timeSheetSchedular.TimeSheetDailySyncAsync(cancellationToken);

            _logger.LogInformation("Employee timesheet job completed successfully.");
        }
    }
}
