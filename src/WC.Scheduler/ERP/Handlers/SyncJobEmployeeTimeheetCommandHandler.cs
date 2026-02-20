using MediatR;

using Microsoft.Extensions.Logging;

using System.Runtime;

using WC.Data.Command.IRepository.ERP;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Shared.Config;

namespace WC.Scheduler.ERP.Handlers
{
    class SyncJobEmployeeTimeheetCommandHandler : IRequestHandler<SyncJobEmployeeTimeheetCommand, bool>
    {
        private readonly ILogger<SyncJobEmployeeTimeheetCommandHandler> _logger;
        private readonly ITimeSheetSyncRepository _timeSheetRepository;
        private readonly IEmailNotificationService _emailService;
        private readonly ConfigurationOptions _settings;
        
        public SyncJobEmployeeTimeheetCommandHandler( ILogger<SyncJobEmployeeTimeheetCommandHandler> logger, ITimeSheetSyncRepository timeSheetRepository, IEmailNotificationService emailService, ConfigurationOptions settings)
        {
            _logger = logger;
            _timeSheetRepository = timeSheetRepository;
            _emailService = emailService;
            _settings = settings;
        }
        public async Task<bool> Handle(SyncJobEmployeeTimeheetCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling JobEmployeeTimeheetCommand...");
            (bool isResult, string emailBody) qResult;
            try
            {
                qResult = await _timeSheetRepository.UpsertJobEmployeeTimeSheetAsync(request.TimeSheets, cancellationToken);
                if (!qResult.isResult && !string.IsNullOrEmpty(qResult.emailBody))
                {
                    _logger.LogWarning("Some job employee timesheets failed to sync. Sending failure email...");
                }
            }
            catch (Exception aex)
            {
                _logger.LogError(aex, "Error occurred while syncing job employee timesheet to the repository.");
                return false;
            }
            
            return qResult.isResult;
        }
    }
}
