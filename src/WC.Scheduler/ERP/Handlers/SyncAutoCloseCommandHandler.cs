using MediatR;

using Microsoft.Extensions.Logging;

using WC.Data.Command.IRepository.ERP;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Shared.Config;

namespace WC.Scheduler.ERP.Handlers
{
    public partial class SyncEmployeesCommandHandler
    {
        public class SyncAutoCloseCommandHandler : IRequestHandler<SyncAutoArchiveCommand, bool>
        {

            private readonly IAutoArchiveStatusRepository _autoCloseStatus;
            private readonly ILogger<SyncAutoCloseCommandHandler> _logger;
            private readonly ConfigurationOptions _settings;
            private readonly IEmailNotificationService _emailService;

            public SyncAutoCloseCommandHandler(IAutoArchiveStatusRepository autoCloseStatus, ILogger<SyncAutoCloseCommandHandler> logger, ConfigurationOptions settings, IEmailNotificationService emailService)
            {
                _autoCloseStatus = autoCloseStatus;
                _logger = logger;
                _emailService = emailService;
                _settings = settings;

            }

            public async Task<bool> Handle(SyncAutoArchiveCommand request, CancellationToken cancellationToken)
            {
                var systemUser = _settings.TenantDetails.AppOnlyFlow.SystemUser;
                var archiveHours = _settings.ERP.ArchiveHours;
                var jobArchiveSyncResult = await _autoCloseStatus.AutoArchiveStatus(archiveHours, systemUser, cancellationToken);
                if (!jobArchiveSyncResult.IsSuccess)
                {
                    _logger.LogError("Job Archive synchronization failed.");
                    return false;
                }
                _logger.LogInformation("Job Archive sync complete.");
               if (jobArchiveSyncResult.IsSuccess && !string.IsNullOrEmpty(jobArchiveSyncResult.EmailBody))
                {
                    _logger.LogWarning("Some job archive statuses failed to sync. Sending failure email...");
                }
                return true;
            }
        }

    }
}
