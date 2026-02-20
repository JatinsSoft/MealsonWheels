using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Refit;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Query.Dto.Admin;
using WC.Data.Shared.Enums;
using WC.Integration.Command.Sharepoint;
using WC.Integration.DTO;
using WC.Integration.Query.Process;
using WC.Scheduler.ERP;
using WC.Security.TokenProvider.ITokenServices;
using WC.Shared.Config;


namespace WC.Scheduler.Orchestrator
{
    public class SharePointJobService : IAdminSharepointSync
    {
        private readonly ISharePointJobApi _spJobCommandApi;
        private readonly Integration.Query.Sharepoint.ISharePointJobApi _spJobQueryApi;
        private readonly ILogger<SharePointJobService> _logger;
        private readonly string _siteLibraryRelative;
        private readonly IJobSyncRepository _jobSyncRepository;
        private readonly ConfigurationOptions _settings;
        private readonly IMediator _mediator;
        private readonly IServiceScopeFactory _scopeFactory;

        private string GetBuFolderRelative(string bu) => $"{_siteLibraryRelative}/{SharedHelper.NormalizeScope(bu)}";
        private string GetJobFolderRelative(string bu, string jobId) => $"{GetBuFolderRelative(bu)}/{SharedHelper.NormalizeScope(jobId)}";
        private string GetSectionFolderRelative(string bu, string jobId, int section) => $"{GetJobFolderRelative(bu, jobId)}/Section{section}";
        private string GetSubSectionFolderRelative(string bu, string jobId, int section, string subSection) => $"{GetJobFolderRelative(bu, jobId)}/Section{section}/{subSection}";
        private string GetSupplementSectionRelative(string bu, string jobId) => $"{GetBuFolderRelative(bu)}/{SharedHelper.NormalizeScope(jobId)}/Supplement";

        public SharePointJobService(ISharePointJobApi spJobCommandApi,
            WC.Integration.Query.Sharepoint.ISharePointJobApi spJobQueryApi,
            ConfigurationOptions settings, ILogger<SharePointJobService> logger, IJobSyncRepository jobSyncRepository, IMediator mediator, IServiceScopeFactory scopeFactory)
        {  
            _spJobCommandApi = spJobCommandApi;
            _spJobQueryApi = spJobQueryApi;
            _siteLibraryRelative = settings.TenantDetails.FolderDetails.DocumentLibraryPath;
            _logger = logger;
            _jobSyncRepository = jobSyncRepository;
            _settings = settings;
            _mediator = mediator;
            _scopeFactory = scopeFactory;
        }

        public async Task EnsureJobStructureAndPermissionsAsync(WC.Shared.DTO.Job.Job job, List<string> qrmgEmails, List<string> rnqpillarEmails)
        {
            try
            {
                // 1) Ensure BU folder
                var buFolder = GetBuFolderRelative(job.Bu);

                var buFolderExists = await CheckIfBuFolderExitsAndCreateNewIfNotAsync(buFolder);

                if (!buFolderExists)
                {
                    // Break inheritance on BU folder 
                    await SafeBreakInheritance(buFolder);
                    
                    await GrantPermissionOnFolder(buFolder, qrmgEmails, SharePointRoleDefIds.FullControl);
                    await GrantPermissionOnFolder(buFolder, rnqpillarEmails, SharePointRoleDefIds.FullControl);
                }

                // 2) Ensure Job folder
                var jobFolder = GetJobFolderRelative(job.Bu, job.ErpJobId);

               bool existingJobFolder =  await EnsureFolderExistsAsync(jobFolder);

                if (!existingJobFolder)
                {
                    // 3) Break inheritance on job folder (so only assigned users can access)
                    await SafeBreakInheritance(jobFolder);
                }

                // 4) Ensure sections 1..9 and let them inherit from job folder (no need to break again)
                for (int i = 1; i <= _settings.Integrations.DocumentSections; i++)
                {
                    var section = GetSectionFolderRelative(job.Bu, job.ErpJobId, i);
                    await EnsureFolderExistsAsync(section);
                }

                var getsection1 = GetSectionFolderRelative(job.Bu, job.ErpJobId, 1);
                var isSectionExist = await EnsureFolderExistsAsync(getsection1);
                if (isSectionExist)
                {
                    var subSections = await GetSubSections();
                    foreach (var subSection in subSections)
                    {
                        var splitsub = subSection.Split('/')[0];
                        var subSectionFolder = GetSubSectionFolderRelative(job.Bu, job.ErpJobId, 1, splitsub);
                        var subf = await EnsureFolderExistsAsync(subSectionFolder);
                    }
                }

                // 5) Assign permissions for each role (EP, EL, EQR)
                // Assign at job folder level → inherited by sections
                var allUsers = new List<(string email, string role)>();

                allUsers.AddRange(job.Ep.Select(e => (e, "EP")));
                allUsers.AddRange(job.El.Select(e => (e, "EL")));
                allUsers.AddRange(job.Eqr.Select(e => (e, "EQR")));

                // remove duplicates
                var uniqueUsers = allUsers.GroupBy(x => x.email).Select(g => g.First()).ToList();
                foreach (var (email, role) in uniqueUsers)
                {
                    await AssignSharePointPermissionAsync(email, jobFolder, SharePointRoleDefIds.Contribute);
                }

                if (!existingJobFolder)
                {
                    await GrantPermissionOnFolder(jobFolder, qrmgEmails, SharePointRoleDefIds.FullControl);
                    await GrantPermissionOnFolder(jobFolder, rnqpillarEmails, SharePointRoleDefIds.FullControl);
                }  
                
                await _jobSyncRepository.SaveJobSyncSuccess(job.JobId, job.JobCode, false, false,true, CancellationToken.None);
            }
            catch(Exception e)
            {
                _logger.LogError(e, "Error ensuring job structure and permissions for job {job}", job.JobId);
                await _jobSyncRepository.SaveJobSyncFailure(job.JobId, job.JobCode, $"Error ensuring job structure and permissions: {e.Message}", null, null, true, CancellationToken.None);
                
            }
        }

        public async Task EnsureBusinessUnitMapping(List<BusinessUnitEmailDto> buList)
        {
            _logger.LogInformation( "EnsureBusinessUnitMapping started. Total BusinessUnits: {Count}", buList?.Count ?? 0);

            _logger.LogDebug( "BusinessUnit list payload: {@BuList}",buList);

            foreach (var bu in buList)
            {
                try
                {
                    _logger.LogInformation("BusinessUnit: {Bu}", bu);
                    // 1) Ensure BU folder
                    var buFolder = GetBuFolderRelative(bu.BusinessUnitName);
                    _logger.LogInformation("BusinessUnit Folder in Sharepoint: {BuFolder}", buFolder);

                    var isBuExist = await CheckIfBuFolderExitsAndCreateNewIfNotAsync(buFolder);
                    _logger.LogInformation("BusinessUnit Folder Exist in Sharepoint: {IsBuExist}", isBuExist);
                    if (isBuExist)
                    {
                        _logger.LogWarning("BU Folder exist for {buFolder}", buFolder);
                        continue;
                    }
                    await SafeBreakInheritance(buFolder);
                }
                catch (ApiException aex)
                {
                    _logger.LogError(aex, $"Error while ensuring bu mapping: {aex.Message}");
                }
            }
        }

        private async Task<bool> EnsureFolderExistsAsync(string serverRelativeUrl)
        {
            try
            {
                var resp = await _spJobQueryApi.GetFolder(serverRelativeUrl);
                
                await resp.EnsureSuccessStatusCodeAsync();
                
                if (resp.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                // create folder
                var createPayload = new CreateFolderPayload
                {
                    ServerRelativeUrl = serverRelativeUrl
                };
                
                try
                {
                    var createFolderResp = await _spJobCommandApi.CreateFolder(createPayload);
                    createFolderResp.EnsureSuccessStatusCode();
                }
                catch (Exception aex)
                {
                    _logger.LogError(aex, $"Error while creating folder {serverRelativeUrl}: {aex.Message}");

                    return false;
                }
                
                return false;
            }
            catch (Exception aex)
            {
                _logger.LogError(aex, $"Error while ensuring folder exists {serverRelativeUrl}: {aex.Message}");

                return false;
            }
            return false;
        }

        private async Task<bool> CheckIfBuFolderExitsAndCreateNewIfNotAsync(string serverRelativeUrl)
        {
            try
            {
                var resp = await _spJobQueryApi.GetFolder(serverRelativeUrl);

                await resp.EnsureSuccessStatusCodeAsync();

                if (resp.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                var createPayload = new CreateFolderPayload
                {
                    ServerRelativeUrl = serverRelativeUrl
                };

                
                try
                {
                    var createFolderResp = await _spJobCommandApi.CreateFolder(createPayload);
                    createFolderResp.EnsureSuccessStatusCode();
                }
                catch (Exception aex)
                {
                    _logger.LogError(aex, $"Error while creating BU folder {serverRelativeUrl}: {aex.Message}");

                    return false;
                }

                return false;
            }
            catch (Exception aex)
            {
                _logger.LogError(aex, $"Error while ensuring BU folder exists {serverRelativeUrl}: {aex.Message}");

                return false;
            }
            return false;
        }

        private async Task SafeBreakInheritance(string serverRelativeUrl)
        {
            try
            {
                var res =  await _spJobCommandApi.BreakRoleInheritance(serverRelativeUrl);
                res.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                // 400 or conflict if already broken; ignore or log
                _logger.LogError(ex, "Break inheritance maybe already applied for {folder}", serverRelativeUrl);
                _logger.LogError($"Error while breaking inheritance on folder {serverRelativeUrl}: {ex.Message}");
            }
        }

        private async Task<bool> GrantPermissionOnFolder(string folder, List<string> emails, int defId)
        {
            foreach (var email in emails)
            {
                await AssignSharePointPermissionAsync(email, folder, defId);
            }

            return true;

        }
        private async Task<bool> AssignSharePointPermissionAsync(string email,string folder,int defId)
        {
            try
            {
                // 1. Ensure the user exists in SharePoint
                var ensureResp = await _spJobCommandApi.EnsureUser(new { logonName = $"i:0#.f|membership|{email}" });
                await ensureResp.EnsureSuccessStatusCodeAsync();

                if (!ensureResp.IsSuccessStatusCode)
                {
                    _logger.LogWarning("EnsureUser failed for {email}", email);
                    return false;
                }

                // extract user ID from SP response
                int userId = ensureResp.Content.d.Id;

                // 2. Add role assignment
                var escapedFolder = Uri.EscapeDataString(folder);

                var addRoleAssignmentResponse = await _spJobCommandApi.AddRoleAssignment(escapedFolder,userId,defId);
                addRoleAssignmentResponse.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception aex)
            {
                _logger.LogError(aex,"Error assigning permission for {email} on folder {folder}",email, folder);

                return false;
            }
        }

        public async Task<List<string>> GetSubSections()
        {
            using var scope = _scopeFactory.CreateScope();

            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var subSections = await mediator.Send(new GetSubSectionsQuery());

            return subSections.Payload!;
        }

        public async Task<bool> EnsureSupplementSectionAsync(string bu, string JobId)
        {
            try
            {
                var supplementFolder = GetSupplementSectionRelative(bu, JobId);
                var resp = await _spJobQueryApi.GetFolder(supplementFolder);
                await resp.EnsureSuccessStatusCodeAsync();
                if (resp.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                var createPayload = new CreateFolderPayload
                {
                    ServerRelativeUrl = GetSupplementSectionRelative(bu, JobId)
                };
                try
                {
                    var createFolderResp = await _spJobCommandApi.CreateFolder(createPayload);
                    createFolderResp.EnsureSuccessStatusCode();
                }
                catch (Exception aex)
                {
                    _logger.LogError(aex, $"Error while creating Supplement folder for job {JobId}: {aex.Message}");
                    return false;
                }
                return true;
            }
            catch (Exception aex)
            {
                _logger.LogError(aex, $"Error while ensuring Supplement folder exists for job {JobId}: {aex.Message}");
                return false;
            }
            return false;
        }


        #region === GRANT/REVOKE METHODS ===

        /// <summary>
        /// Grants permissions for a list of jobs for a given user and role.
        /// </summary>

        private async Task<int?> GetOrCreateUserIdAsync(string email)
        {
            try
            {
                var ensureResp = await _spJobCommandApi.EnsureUser(new { logonName = $"i:0#.f|membership|{email}" });
                await ensureResp.EnsureSuccessStatusCodeAsync();
                if (!ensureResp.IsSuccessStatusCode)
                {
                    _logger.LogWarning("EnsureUser failed for {email}", email);
                    return null;
                }
                return ensureResp.Content.d.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring user {email}", email);
                return null;
            }
        }

        public async Task<bool> GrantPermissionsTeamAccess(string JobId, string bU, string email, CancellationToken cancellationToken)
        {
            bool allSuccess = true;
            var roleIdSharepoint = SharePointRoleDefIds.Contribute; // default role
            var userId = await GetOrCreateUserIdAsync(email);
            if (userId == null)
            {
                _logger.LogWarning("Cannot grant permissions: user {email} not found or failed to ensure.", email);
                return false;
            }
           
                var jobFolder = GetJobFolderRelative(SharePointOnlineTokenProvider.NormalizeScope(bU),
                    SharePointOnlineTokenProvider.NormalizeScope(JobId));
                await EnsureFolderExistsAsync(jobFolder);
                try
                {
                    var ensureResp = await _spJobCommandApi.EnsureUser(new { logonName = $"i:0#.f|membership|{email}" });
                    await ensureResp.EnsureSuccessStatusCodeAsync();
                    if (!ensureResp.IsSuccessStatusCode) { _logger.LogWarning("EnsureUser failed for {email}", email); }

                    int uId = ensureResp.Content.d.Id;

                    int defId = SharePointRoleDefIds.Contribute; // give write access for EP/EL/EQR

                    var addRoleAssignmentResponse = await _spJobCommandApi.AddRoleAssignment(Uri.EscapeDataString(jobFolder), uId, defId);
                    addRoleAssignmentResponse.EnsureSuccessStatusCode();
                }
                catch (ApiException aex)
                {
                    _logger.LogError(aex, "Error assigning team permission for {email}", email);
                }

            return false;
        }

        public async Task<bool> GrantPermissionsAdmin(int roleId, string bU, string email, CancellationToken cancellationToken)
        {
            bool allSuccess = true;
            var roleIdSharepoint = SharePointRoleDefIds.Contribute; // default role
            var userId = await GetOrCreateUserIdAsync(email);
            if (userId == null)
            {
                _logger.LogWarning("Cannot grant permissions: user {email} not found or failed to ensure.", email);
                return false;
            }

            if (roleId == (int)Roles.QualityRiskManagementGroupLeader)
            {
                var buList = await _jobSyncRepository.GetBusinessUnitsAsync(cancellationToken);
                var isgranted = await GrantQrmgRole(buList, email);
                if (isgranted)
                {
                    _logger.LogInformation("Granted QRM Group Leader role to {Email} on all BU folders", email);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Failed to grant QRM Group Leader role to {Email} on all BU folders", email);
                    return false;
                }
                    
            }
            else if (roleId == (int)Roles.RiskAndQualityPillarLeader)
            {
                var buFolder = GetBuFolderRelative(SharePointOnlineTokenProvider.NormalizeScope(bU));

                await CheckIfBuFolderExitsAndCreateNewIfNotAsync(buFolder);
               var rqPillarPermission =  await GrantRqPillarRole(buFolder, email);
                if(rqPillarPermission)
                {
                    _logger.LogInformation("Granted R&Q Pillar Leader role to {Email} on BU folder {Folder}", email, buFolder);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Failed to grant R&Q Pillar Leader role to {Email} on BU folder {Folder}", email, buFolder);
                    return false;
                }
                    
            }
            
            return false;
        }

        private async Task<bool> GrantRqPillarRole(string folder, string email)
        {
            try
            {
                var isAssigned = await AssignSharePointPermissionAsync(email, folder, SharePointRoleDefIds.FullControl);

                if (isAssigned)
                {
                    _logger.LogInformation("Granted R&Q Pillar Leader role to {Email} on folder {Folder}", email,folder);
                }
                else
                {
                    _logger.LogWarning("Failed to grant R&Q Pillar Leader role to {Email} on folder {Folder}",email, folder);
                }

                return isAssigned;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while granting R&Q Pillar Leader role to {Email} on folder {Folder}", email, folder);
                return false;
            }
        }


        private async Task<bool> GrantQrmgRole(List<BusinessUnitEmailDto> buList, string email)
        {
            if (buList == null || !buList.Any())
            {
                _logger.LogWarning("GrantQrmgRole failed: BU list is null or empty for email {Email}.", email);
                return false;
            }

            bool anySuccess = false;

            foreach (var bu in buList)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(bu?.BusinessUnitName))
                    {
                        _logger.LogError("GrantQrmgRole: Invalid BU name encountered for email {Email}.", email);
                        continue;
                    }
                    
                    var normalizedBuName = SharePointOnlineTokenProvider.NormalizeScope(bu.BusinessUnitName);

                    var buFolder = GetBuFolderRelative(normalizedBuName);

                    try
                    {
                        await CheckIfBuFolderExitsAndCreateNewIfNotAsync(buFolder);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "GrantQrmgRole: Failed to create/find folder '{Folder}' for email {Email}.",
                            buFolder, email);
                        continue;
                    }

                    // Assign SharePoint permissions
                    bool isAssigned = false;
                    try
                    {
                        isAssigned = await AssignSharePointPermissionAsync(email, buFolder, SharePointRoleDefIds.FullControl);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex,
                            "GrantQrmgRole: Exception during permission assignment for email {Email} on folder {Folder}.",
                            email, buFolder);
                    }

                    if (!isAssigned)
                    {
                        _logger.LogWarning("GrantQrmgRole: Permission assignment FAILED for email {Email} on folder {Folder}.",
                            email, buFolder);
                    }
                    else
                    {
                        _logger.LogInformation("GrantQrmgRole: Permission assignment SUCCESS for email {Email} on folder {Folder}.",
                            email, buFolder);
                        anySuccess = true;
                    }
                }
                catch (Exception ex)
                {
                    // This will catch ANY unexpected exception inside loop
                    _logger.LogError(ex,
                        "GrantQrmgRole: Unexpected failure while processing BU '{BuName}' for email {Email}.",
                        bu?.BusinessUnitName, email);
                }
            }

            if (!anySuccess)
            {
                _logger.LogError("GrantQrmgRole: ALL permission assignments FAILED for email {Email}.", email);
                return false;
            }

            _logger.LogInformation("GrantQrmgRole: Completed with at least one successful assignment for email {Email}.", email);
            return true;
        }



        public async Task<bool> RevokePermissionsAdmin(int roleId, string bU,  string email, CancellationToken cancellationToken)
        {
            bool allSuccess = true;
            var roleIdSharepoint = SharePointRoleDefIds.Contribute; // default role
            var userId = await GetOrCreateUserIdAsync(email);
            if (userId == null)
            {
                _logger.LogWarning("Cannot grant permissions: user {email} not found or failed to ensure.", email);
                return false;
            }

            if (roleId == (int)Roles.QualityRiskManagementGroupLeader)
            {
                var buList = await _jobSyncRepository.GetBusinessUnitsAsync(cancellationToken);
                foreach (var bu in buList)
                {
                    var jobFolder = GetBuFolderRelative(SharePointOnlineTokenProvider.NormalizeScope(bu.BusinessUnitName));
                    var isBu = await CheckIfBuFolderExitsAndCreateNewIfNotAsync(jobFolder);
                        try
                        {
                            var ensureResp = await _spJobCommandApi.EnsureUser(new { logonName = $"i:0#.f|membership|{email}" });
                            await ensureResp.EnsureSuccessStatusCodeAsync();
                            if (!ensureResp.IsSuccessStatusCode) { _logger.LogWarning("EnsureUser failed for {email}", email); }

                            int uId = ensureResp.Content.d.Id;
                            
                            if (isBu)
                            {
                                var response = await _spJobCommandApi.RemoveRoleAssignment(jobFolder, uId);
                                response.EnsureSuccessStatusCode();
                                var res = await response.Content.ReadAsStringAsync();
                            }
                            else
                            {
                                _logger.LogError($"{jobFolder} Not Found");
                                break;
                            }
                        }
                        catch (ApiException aex)
                        {
                            _logger.LogError(aex, "Error revoking permission for {email}", email);
                        }
                }

            }
            else if (roleId == (int)Roles.RiskAndQualityPillarLeader)
            {
                var buFolder = GetBuFolderRelative(bU);
                await CheckIfBuFolderExitsAndCreateNewIfNotAsync(buFolder);
                try
                {
                    var ensureResp = await _spJobCommandApi.EnsureUser(new { logonName = $"i:0#.f|membership|{email}" });
                    await ensureResp.EnsureSuccessStatusCodeAsync();
                    if (!ensureResp.IsSuccessStatusCode) { _logger.LogWarning("EnsureUser failed for {email}", email); }

                    int uId = ensureResp.Content.d.Id;

                    int defId = SharePointRoleDefIds.Contribute; // give write access for EP/EL/EQR

                    var response = await _spJobCommandApi.RemoveRoleAssignment(buFolder, uId);
                    response.EnsureSuccessStatusCode();
                    var res = await response.Content.ReadAsStringAsync();
                }
                catch (ApiException aex)
                {
                    _logger.LogError(aex, "Error revoking permission for {email}", email);
                }
            }
            return allSuccess;
        }

        public async Task<bool> RevokePermissionsTeamAccess(string JobId, string bU, string email, CancellationToken cancellationToken)
        {
            bool allSuccess = true;
            var roleIdSharepoint = SharePointRoleDefIds.Contribute; // default role
            var userId = await GetOrCreateUserIdAsync(email);
            if (userId == null)
            {
                _logger.LogWarning("Cannot revoke permissions: user {email} not found or failed to ensure.", email);
                return false;
            }
            
            var jobFolder = GetJobFolderRelative(
                SharePointOnlineTokenProvider.NormalizeScope(bU),
                SharePointOnlineTokenProvider.NormalizeScope(JobId));
            await EnsureFolderExistsAsync(jobFolder);
            try
            {
                var ensureResp = await _spJobCommandApi.EnsureUser(new { logonName = $"i:0#.f|membership|{email}" });
                await ensureResp.EnsureSuccessStatusCodeAsync();
                if (!ensureResp.IsSuccessStatusCode) { _logger.LogWarning("EnsureUser failed for {email}", email); }

                int uId = ensureResp.Content.d.Id;

                var response = await _spJobCommandApi.RemoveRoleAssignment(jobFolder, uId);
                response.EnsureSuccessStatusCode();
                var res = await response.Content.ReadAsStringAsync();
            }
            catch (ApiException aex)
            {
                _logger.LogError(aex, "Error revoking team permission for {email}", email);
            }

            return false;
        }

    }
}
#endregion