using AutoMapper;

using MediatR;

using Microsoft.Extensions.Logging;

using WC.Data.Command.Dto;
using WC.Data.Command.IRepository.ERP;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Integration.Query.Process;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Shared.Config;


namespace WC.Scheduler.ERP.Handlers
{
    public class SyncJobRoleAccessCommandHandler(
        IErpJobRoleAccessService erpJobRoleAccessService,
        IJobRoleAccessSyncRespository jobRoleAccessSyncRespository,
        IMapper mapper,
        ILogger<SyncJobRoleAccessCommandHandler> logger,
        ConfigurationOptions settings,
        IAdminSharepointSync adminSharepointSync,
        IEmailNotificationService emailService) : IRequestHandler<SyncJobRoleAccessCommand, bool>
    {
        private readonly IJobRoleAccessSyncRespository _jobRoleAccessSyncRespository = jobRoleAccessSyncRespository;
        private readonly IErpJobRoleAccessService _erpJobRoleAccessService = erpJobRoleAccessService;
        private readonly ILogger<SyncJobRoleAccessCommandHandler> _logger = logger;
        private readonly IMapper _mapper = mapper;
        private readonly ConfigurationOptions _settings = settings;
        private readonly IAdminSharepointSync _adminSharepointSync = adminSharepointSync;
        private readonly IEmailNotificationService _emailService = emailService;

        public async Task<bool> Handle(SyncJobRoleAccessCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching job role access changes from ERP...");

            var jobRoleAccessChanges = await _erpJobRoleAccessService.JobRoleAccessChanges(cancellationToken);
            _logger.LogInformation("Inserting or updating {Count} job role access in DB...", jobRoleAccessChanges.Count);

            /** LOGIC CALL TO INSERT OR UPDATE JOB ROLE ACCESS IN DB **/
            (List<SharepointRoleChange> roleChange, string emailBody) jobRoleAccessChangesSyncResult;

            try
            {
                jobRoleAccessChangesSyncResult = await _jobRoleAccessSyncRespository.SynchronizeJobRoleAccessAsync(
                    _mapper.Map<List<WC.Data.Command.Dto.RoleUpdateDto>>(jobRoleAccessChanges), _settings.TenantDetails.AppOnlyFlow.SystemUser, cancellationToken);
                if (jobRoleAccessChangesSyncResult.roleChange != null)
                {
                    foreach (var roleChange in jobRoleAccessChangesSyncResult.roleChange)
                    {
                        if (string.IsNullOrEmpty(roleChange.Email) && string.IsNullOrEmpty(roleChange.Bu) && string.IsNullOrEmpty(roleChange.JobId))
                        {
                            _logger.LogWarning("Invalid data for role change. JobId: {JobId}, BU: {Bu}, Email: {Email}", roleChange.JobId, roleChange.Bu, roleChange.Email);
                            jobRoleAccessChangesSyncResult.emailBody += $"Job - {roleChange.JobId} : Data missing for Permissions<br/>";
                            continue;
                        }
                        try
                        {
                            if (roleChange.IsCreated && roleChange.IsNewUser)
                            {

                                await _adminSharepointSync.GrantPermissionsTeamAccess(roleChange.JobId, roleChange.Bu, roleChange.Email, cancellationToken);
                            }
                            else if (!roleChange.IsCreated && !roleChange.IsNewUser)
                            {
                                await _adminSharepointSync.RevokePermissionsTeamAccess(roleChange.JobId, roleChange.Bu, roleChange.Email, cancellationToken);
                            }
                            else if (!roleChange.IsCreated && roleChange.IsNewUser)
                            {
                                await _adminSharepointSync.GrantPermissionsTeamAccess(roleChange.JobId, roleChange.Bu, roleChange.Email, cancellationToken);
                            }
                        }
                        catch (Exception aex)
                        {
                            _logger.LogError(aex, "Error occurred while updating SharePoint permissions for JobCode: {JobCode}, Email: {Email}. Error: {Message}", roleChange.JobId, roleChange.Email, aex.Message);

                            return false;
                        }
                    }

                    _logger.LogInformation("{Count} Job role access changes updated successfully in DB...", jobRoleAccessChanges.Count);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while synchronizing job role access changes: {Message}", ex.Message);
                return false;
            }
        }
    }
}
