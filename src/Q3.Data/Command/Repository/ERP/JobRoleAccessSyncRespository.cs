using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using WC.Data.Command.Dto;
using WC.Data.Command.EFContext;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Shared.Enums;
using WC.Data.Shared.Extensions;

namespace WC.Data.Command.Repository.ERP
{
    public class JobRoleAccessSyncRespository :IJobRoleAccessSyncRespository
    {
        private readonly WcEdmsCommandContext _context;
        private readonly ILogger<JobRoleAccessSyncRespository> _logger;
        


        public JobRoleAccessSyncRespository(WcEdmsCommandContext context, ILogger<JobRoleAccessSyncRespository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(List<SharepointRoleChange>, string EmailBody)> SynchronizeJobRoleAccessAsync(List<RoleUpdateDto> jobRoleAccess, string systemUser, CancellationToken cancellationToken)
        {
            try
            {
                var roleChangeResponse = await SyncJobMembersWithERPAsync(jobRoleAccess, systemUser, cancellationToken);
                
                return roleChangeResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error during job role access synchronization: {ex.Message}");
            }

            return (new List<SharepointRoleChange>(), string.Empty);
        }

        private List<(RoleUpdateDto Job, RoleTypesDto Role, JobAccessRoleChangesDto Change)> JobRoleAccessBasedOnChangeTypes(
        List<RoleUpdateDto> jobRoleAccessData, string changeType, ref string emailBody)
        {
            var result = new List<(RoleUpdateDto, RoleTypesDto, JobAccessRoleChangesDto)>();
            var allJobs = _context.Jobs.AsNoTracking().ToList();    
            
            foreach (var job in jobRoleAccessData.Where(j => j.RoleTypes != null))
            {
                foreach (var role in job.RoleTypes)
                {
                    _logger.LogInformation("Processing Job:\n{Job}", JsonConvert.SerializeObject(job, Formatting.Indented)
     );
                    var validate = allJobs.FirstOrDefault(j => j.ErpJobId == job.JobId);
                    if (role.Changes == null 
                    && validate == null 
                    && (validate!.Erpstatus.ToLower() == "close"  ))
                    {
                        _logger.LogInformation("Skipping JobId {JobId} as it is closed or role changes are null.", job.JobId);
                        emailBody += $"JobId - {job.JobId} : Cannot Sync Role {role.RoleType} - Data Invalid<br/>";
                        continue;
                    }

                    foreach (var change in role.Changes!.Where(c => c.ChangeType?.Equals(changeType, StringComparison.OrdinalIgnoreCase) == true))
                    {
                        result.Add((job, role, change));
                        _logger.LogInformation("Identified {ChangeType} for JobId {JobId}, RoleType {RoleType}, OldEmployeeID {OldEmployeeID}, NewEmployeeID {NewEmployeeID}",
                           changeType,
                           job.JobId,
                           role.RoleType,
                           change.OldEmployeeID,
                           change.NewEmployeeID
                       );
                    }
                }
            }

            return result;
        }

        public async Task<(List<SharepointRoleChange>, string EmailBody)> SyncJobMembersWithERPAsync(List<RoleUpdateDto> erpData, string systemUser, CancellationToken ct)
        {
            string  emailBody = string.Empty;
            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                List<SharepointRoleChange> roleChanges = new List<SharepointRoleChange>();

                // Get system user ID
                var updatedBy = (await _context.Users.FirstOrDefaultAsync(u => u.Email == systemUser, ct))?.UserId ?? 0;

                // Fetch all roles once
                var roles = await _context.Roles.ToListAsync(ct);
                var jobs = await _context.Jobs.AsNoTracking().ToListAsync(ct);
                // Handle UPDATE changes
                var updateChanges = JobRoleAccessBasedOnChangeTypes(erpData, "update", ref emailBody);
                foreach (var (job, role, change) in updateChanges)
                {
                    // Map ERP JobID to Jobs table
                    var jobEntity = jobs.FirstOrDefault(j => j.ErpJobId == job.JobId);
                    if (jobEntity == null)
                    {
                        _logger.LogWarning("Skipping JobId {JobId}: Not found in Jobs table.", job.JobId);
                        emailBody += $"JobId {job.JobId}: Not found Database.<br/>";
                        continue;

                    }
                    

                    var newUser = await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == change.NewEmployeeID, ct);
                    if (newUser == null)
                    {
                        emailBody += $"JobId {job.JobId}: {change.NewEmployeeID} not found.<br/>";
                        continue;
                    }

                    // Find old JobMember
                    var oldMember = await _context.JobMembers
                        .Include(jm => jm.Role)
                        .Include(jm => jm.User)
                        .FirstOrDefaultAsync(jm =>
                            jm.IsActive &&
                            jm.User.EmployeeId == change.OldEmployeeID &&
                            jm.JobId == jobEntity.JobId &&
                            jm.Role.RoleMoniker == role.RoleType, ct);

                    var BusinessUnitName = oldMember != null
                        ? (await _context.BusinessUnits.FirstOrDefaultAsync(bu => bu.BusinessUnitId == oldMember.BusinessUnitId, ct))?.Name
                        : string.Empty;
                    if(BusinessUnitName == null)
                    {
                        _logger.LogInformation("UPDATE : Calculated Business Unit Name: {BusinessUnitName} from OldMember", BusinessUnitName);
                        emailBody += $"JobId {job.JobId}: Business Unit not found for Existing Member.<br/>";
                        continue;
                    }
                  
                    int userId = (await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == change.NewEmployeeID, ct))?.UserId ?? 0;
                    _logger.LogInformation("UPDATE: New Employee ID {NewEmployeeID}", change.NewEmployeeID);
                    var roleEntity = roles.FirstOrDefault(r => r.RoleMoniker == role.RoleType);
                    _logger.LogInformation("UPDATE: Mapped Role Type {RoleType} to Role Entity : {RoleEntity}", role.RoleType, roleEntity);
                    var exists = await _context.JobMembers.AnyAsync(jm =>
                    jm.JobId == jobEntity.JobId &&
                    jm.UserId == userId &&
                    jm.RoleId == roleEntity.RoleId &&
                    jm.IsActive,
                    ct);

                    if (exists)
                    {
                        _logger.LogInformation(
                            "JobMember already exists. JobId={JobId}, UserId={UserId}, Role={Role}",
                            jobEntity.JobId, userId, role.RoleType);
                        emailBody += $"JobId {job.JobId}: JobMember already exists<br/>";
                        continue;
                    }

                    if (oldMember != null || change.OldEmployeeID == "null")
                    {
                        if (role.RoleType.Equals("ET", StringComparison.OrdinalIgnoreCase))
                        {
                            emailBody += $"JobId {job.JobId}: Update cannot be Performed on ET Role<br/>";
                            continue;
                        }
                        // Deactivate old member
                        oldMember.IsActive = false;
                        oldMember.UpdatedAt = DateTime.Now;
                        oldMember.UpdatedBy = updatedBy;
                        _context.JobMembers.Update(oldMember);

                        _logger.LogInformation("UPDATE: Deactivated old JobMember: {JobMemberId} for Old EmployeeID: {OldEmployeeID}", oldMember.JobMemberId, change.OldEmployeeID);
                        await _context.TeamAccessAuditLogs.AddAsync(new Entities.TeamAccessAuditLog
                        {
                            JobId = oldMember.JobId,
                            MemberUserId = oldMember.UserId,
                            UserRoleId = oldMember.RoleId,
                            JobMemberId = oldMember.JobMemberId,
                            ActionTypeId = (int)AuditActionTypes.TeamAccessActionTypeEnum.DeactivateMember,
                            PerformedByUserId = updatedBy,
                            ActionTimeStamp = DateTime.UtcNow,
                            Remarks = "Deactivated by ERP update"
                        }, ct);

                        var sharepointRoleChange = new SharepointRoleChange
                        {
                            JobId = job.JobId,
                            Bu = BusinessUnitName,
                            Email = await GetUserEmail(oldMember.UserId, ct),
                            IsCreated = false,
                            IsNewUser = false
                        };
                        roleChanges.Add(sharepointRoleChange);

                        _logger.LogInformation("UPDATE : Prepared SharepointRoleChange for deactivated member: {SharepointRoleChange}", JsonConvert.SerializeObject(sharepointRoleChange, Formatting.Indented));

                        // Add new JobMember for NewEmployeeID
                        var newUserId = (await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == change.NewEmployeeID, ct))?.UserId ?? 0;
                        _logger.LogInformation("UPDATE: New Employee ID {NewEmployeeID} to  get UserId: {NewUserId}", change.NewEmployeeID, newUserId);
                        if (newUserId > 0)
                        {
                            bool newMemberExists = await _context.JobMembers.AnyAsync(jm =>
                                jm.IsActive &&
                                jm.JobId == jobEntity.JobId &&
                                jm.UserId == newUser.UserId &&
                                jm.RoleId == oldMember.RoleId,
                                ct);

                            if (newMemberExists)
                            {
                                _logger.LogInformation(
                                    " No New JobMember exists. JobId={JobId}, UserId={UserId}, Role={Role}",
                                    jobEntity.JobId, newUserId, role.RoleType);
                                emailBody += $"JobId {job.JobId}: No New JobMember exists<br/>";
                                continue;

                            }

                            var newJobMember = new Entities.JobMember
                            {
                                JobId = jobEntity.JobId,
                                RoleId = oldMember.RoleId,
                                UserId = newUserId,
                                IsActive = true,
                                CreatedAt = DateTime.Now,
                                CreatedBy = updatedBy
                            };
                            await _context.JobMembers.AddAsync(newJobMember, ct);
                            _logger.LogInformation("UPDATE: New Member added: {NewJobMember}", JsonConvert.SerializeObject(newJobMember, Formatting.Indented));
                            var saveRes = await _context.SaveChangesAsync(ct); 
                            if (saveRes > 0)
                            {
                                var sharepointRoleChangeNew = new SharepointRoleChange
                                {
                                    JobId = job.JobId,
                                    Bu = BusinessUnitName,
                                    Email = await GetUserEmail(newUserId, ct),
                                    IsCreated = true,
                                    IsNewUser = true
                                };
                                roleChanges.Add(sharepointRoleChangeNew);
                                _logger.LogInformation("UPDATE : Prepared SharepointRoleChange for new member: {SharepointRoleChangeNew}", JsonConvert.SerializeObject(sharepointRoleChangeNew, Formatting.Indented));

                                await _context.TeamAccessAuditLogs.AddAsync(new Entities.TeamAccessAuditLog
                                {
                                    JobId = newJobMember.JobId,
                                    MemberUserId = newUserId,
                                    UserRoleId = newJobMember.RoleId,
                                    JobMemberId = newJobMember.JobMemberId,
                                    ActionTypeId = (int)AuditActionTypes.TeamAccessActionTypeEnum.ActivateMember,
                                    PerformedByUserId = updatedBy,
                                    ActionTimeStamp = DateTime.Now,
                                    Remarks = "Activated by ERP update"
                                }, ct);
                            }
                        }
                    }
                }
                string roleUpdates = await AddRoleUpdates(erpData, roles, updatedBy, roleChanges, ct);
                emailBody += roleUpdates;
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return (roleChanges, emailBody);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, $"Error in SyncJobMembersWithERPAsync: {ex.Message}");
                await transaction.RollbackAsync(ct);
                return (new List<SharepointRoleChange>(), string.Empty);
            }
        }

        private async Task<string> AddRoleUpdates(List<RoleUpdateDto> erpData, List<Entities.Role> roles, int updatedBy, List<SharepointRoleChange> roleChanges, CancellationToken ct)
        {
            string emailBody = string.Empty;
            var ignoredRoles = new HashSet<string>(
            new[]
            {
               Roles.EngagementPartner.GetCategory(),
               Roles.EngagementLeader.GetCategory(),
               Roles.EngagementQualityReviewer.GetCategory()
            }.Where(c => !string.IsNullOrWhiteSpace(c)), StringComparer.OrdinalIgnoreCase);

            // Handle ADD/NEW changes
            var addChanges = JobRoleAccessBasedOnChangeTypes(erpData, "add", ref emailBody);
            foreach (var (job, role, change) in addChanges)
            {
                // Map ERP JobID to Jobs table
                var jobEntity = await _context.Jobs.FirstOrDefaultAsync(j => j.ErpJobId == job.JobId, ct);
                _logger.LogInformation("ADD: Mapped ERP JobId {ErpJobId} to Job Entity: {JobEntity}", job.JobId, jobEntity);
                if (jobEntity == null)
                {
                    emailBody += $"JobId {job.JobId}: Not found.<br/>";
                    continue;
                }
                

                int userId = (await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == change.NewEmployeeID, ct))?.UserId ?? 0;
                _logger.LogInformation("ADD: New Employee ID {NewEmployeeID} to get UserId: {UserId}", change.NewEmployeeID, userId);
                var roleEntity = roles.FirstOrDefault(r => r.RoleMoniker == role.RoleType);
                _logger.LogInformation("ADD: Mapped Role Type {RoleType} to Role Entity : {RoleEntity}", role.RoleType, roleEntity);


                if (userId > 0 && roleEntity != null)
                {
                    if (ignoredRoles.Contains(role.RoleType))
                    {
                        if (change.OldEmployeeID != change.NewEmployeeID)
                        {
                            _logger.LogInformation( "ADD : Ignored role change from Old Employee {Old} to New Employee {New}",
                                change.OldEmployeeID,
                                change.NewEmployeeID
                            );

                        }
                        emailBody += $"JobId {job.JobId}: Role change -  {role.RoleType} Cannot be processed for {change.NewEmployeeID}.<br/>";
                        continue;
                    }
                    var exists = await _context.JobMembers.AnyAsync(jm =>
                    jm.JobId == jobEntity.JobId &&
                    jm.UserId == userId &&
                    jm.RoleId == roleEntity.RoleId &&
                    jm.IsActive,
                    ct);

                    if (exists)
                    {
                        _logger.LogInformation(
                            "No JobMember exists. JobId={JobId}, UserId={UserId}, Role={Role}",
                            jobEntity.JobId, userId, role.RoleType);
                        emailBody += $"JobId {job.JobId}: No JobMember exists<br/>";
                        continue;
                    }

                    var newJobMember = new Entities.JobMember
                    {
                        JobId = jobEntity.JobId,
                        BusinessUnitId = jobEntity.BusinessUnitId,
                        RoleId = roleEntity.RoleId,
                        UserId = userId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = updatedBy
                    };
                    await _context.JobMembers.AddAsync(newJobMember, ct);
                    _logger.LogInformation("ADD: New Member added: {NewJobMember}", JsonConvert.SerializeObject(newJobMember, Formatting.Indented));
                    var saveResult = await _context.SaveChangesAsync(ct); // ensure JobMemberId generated
                    if (saveResult > 0)
                    {
                        await _context.TeamAccessAuditLogs.AddAsync(new Entities.TeamAccessAuditLog
                        {
                            JobId = jobEntity.JobId,
                            MemberUserId = userId,
                            UserRoleId = roleEntity.RoleId,
                            JobMemberId = newJobMember.JobMemberId,
                            ActionTypeId = (int)AuditActionTypes.TeamAccessActionTypeEnum.ActivateMember,
                            PerformedByUserId = updatedBy,
                            ActionTimeStamp = DateTime.Now,
                            Remarks = "Activated by ERP add"
                        }, ct);
                        var BusinessUnitName = newJobMember != null ? (await _context.BusinessUnits.FirstOrDefaultAsync(bu => bu.BusinessUnitId == newJobMember.BusinessUnitId, ct))?.Name : string.Empty;
                        if (BusinessUnitName != null)
                        {
                            _logger.LogInformation("ADD : Calculated Business Unit Name: {BusinessUnitName} from NewMember", BusinessUnitName);
                        }
                        else
                        {
                            _logger.LogInformation("ADD : Job - {JobId} No Business Unit Name: {BusinessUnitName} from NewMember", job.JobId, BusinessUnitName);
                            emailBody += $"JobId {job.JobId}: Business Unit not found for New Member.<br/>";
                            continue;
                        }
                        var sharepointRoleChangeNew = new SharepointRoleChange
                        {
                            JobId = job.JobId,
                            Bu = BusinessUnitName,
                            Email = await GetUserEmail(userId, ct),
                            IsCreated = true,
                            IsNewUser = true
                        };
                        roleChanges.Add(sharepointRoleChangeNew);
                        _logger.LogInformation("ADD : Prepared SharepointRoleChange for new member: {SharepointRoleChangeNew}", JsonConvert.SerializeObject(sharepointRoleChangeNew, Formatting.Indented));
                    }
                }
            }

            return emailBody;
        }

        private async Task<string> GetUserEmail(int userId, CancellationToken cancellationToken)
        {
            var userEmail = await _context.Users
               .Where(u => u.UserId == userId)
               .Select(u => u.Email)
               .FirstOrDefaultAsync(cancellationToken);
            return userEmail ?? string.Empty;
        }
    }
}
