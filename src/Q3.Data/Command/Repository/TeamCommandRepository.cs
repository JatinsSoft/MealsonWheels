using Microsoft.EntityFrameworkCore;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using WC.Data.Shared.Extensions;


namespace WC.Data.Command.Repository
{
    public class TeamCommandRepository : ITeamCommandRepository
    {
        private readonly WcEdmsCommandContext _context;
        private List<int> restrictedRoleIds = new List<int> {
                                (int)Roles.EngagementPartner,
                                (int)Roles.EngagementLeader,
                                (int)Roles.EngagementQualityReviewer};
        

        public TeamCommandRepository(WcEdmsCommandContext context)
        {
            _context = context;
        }

        public async Task<(MappingResult mapping, int result, JobMember JobMember)> ChangeTeamMemberStatusAsync(int jobMemberId, bool isActive, int updatedBy, CancellationToken cancellationToken)
        {
            var jobMember = await _context.JobMembers
                .FirstOrDefaultAsync(jm => jm.JobMemberId == jobMemberId, cancellationToken);

            if (jobMember == null)
                return (new MappingResult(string.Empty, string.Empty, string.Empty), 0, new JobMember());

            jobMember.IsActive = isActive;
            jobMember.UpdatedBy = updatedBy;

            _context.Entry(jobMember).Property(j => j.IsActive).IsModified = true;
            _context.Entry(jobMember).Property(j => j.UpdatedBy).IsModified = true;
           
            var result = await _context.SaveChangesAsync(cancellationToken);
            
            var mapping = await GetMapping(jobMember.JobId, jobMember.UserId, cancellationToken);
            if(result > 0)
            {
                return (mapping, result, jobMember);
            }
            return (new MappingResult(string.Empty, string.Empty, string.Empty), 0, new JobMember());
        }

        public async Task<(MappingResult mapping, int result, int JobMemberId)> AddTeamMemberAsync(JobMember teamMember, CancellationToken cancellationToken)
        {
            
            await _context.JobMembers.AddAsync(teamMember, cancellationToken);

           var result =  await _context.SaveChangesAsync(cancellationToken);
            if (result > 0)
            { 
                var mapping = await GetMapping(teamMember.JobId, teamMember.UserId, cancellationToken);
                return (mapping, result,  teamMember.JobMemberId);
            }

                
            return (new MappingResult(string.Empty, string.Empty, string.Empty), 0, 0);

        }

        public async Task<(MappingResult mapping, int result, JobMember JobMember)> UpdateTeamMemberAsync(int jobMemberId, int? newRoleId, string? remark, int updatedBy, CancellationToken cancellationToken)
        {
            var existingMember = await _context.JobMembers
                .FirstOrDefaultAsync(x => x.JobMemberId == jobMemberId, cancellationToken);

            if (existingMember == null)
                return (new MappingResult(string.Empty, string.Empty, string.Empty),0, new JobMember());

            if (newRoleId.HasValue)
            {
                existingMember.RoleId = newRoleId.Value;
                _context.Entry(existingMember).Property(x => x.RoleId).IsModified = true;
            }

            if (!string.IsNullOrWhiteSpace(remark))
            {
                existingMember.Remark = remark;
                _context.Entry(existingMember).Property(x => x.Remark).IsModified = true;
            }

            existingMember.UpdatedBy = updatedBy;
            existingMember.UpdatedAt = DateTime.Now;

            _context.Entry(existingMember).Property(x => x.UpdatedBy).IsModified = true;
            _context.Entry(existingMember).Property(x => x.UpdatedAt).IsModified = true;

            var rowsAffected = await _context.SaveChangesAsync(cancellationToken);
            var mapping = await GetMapping(existingMember.JobId, existingMember.UserId, cancellationToken);
            if (rowsAffected > 0)
                return (mapping, rowsAffected, existingMember);
            return (new MappingResult(string.Empty, string.Empty, string.Empty), 0, new JobMember());
        }

        public async Task<(bool IsValid, string? ErrorMessage)> ValidateAddRoleAsync(int jobId, int roleId, int? jobMemberId = null, int? userId = null, CancellationToken cancellationToken = default)
        {
            //  if same restricted role already exists in this job
            if (restrictedRoleIds.Contains(roleId))
            {
                var existingRoleInJob = await _context.JobMembers
                    .Where(x => x.JobId == jobId
                                && x.RoleId == roleId
                                && x.IsActive
                                && (jobMemberId == null || x.JobMemberId != jobMemberId))
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingRoleInJob != null)
                {
                    var roleName = ((Roles)roleId).GetDescription();
                    return (false, $"Only one active {roleName} is allowed per job. Please deactivate the existing one first.");
                }
            }


            if (userId.HasValue)
            {
                // Check if user already has a restricted role in this job
                var userHasRestrictedRole = await _context.JobMembers
                    .Where(x => x.JobId == jobId
                                && x.UserId == userId.Value
                                && restrictedRoleIds.Contains(x.RoleId)
                                && x.IsActive
                                && (jobMemberId == null || x.JobMemberId != jobMemberId))
                    .AnyAsync(cancellationToken);

                // If user already has EP/EL/EQR, they cannot be assigned ET
                if (userHasRestrictedRole && roleId == (int)Roles.EngagementTeam)
                {
                    return (false, "A user with a restricted role (EP, EL, or EQR) cannot be assigned as Engagement Team (ET).");
                }

                // If user already has ET, and you’re trying to assign them a restricted role
                var userHasET = await _context.JobMembers
                    .Where(x => x.JobId == jobId
                                && x.UserId == userId.Value
                                && x.RoleId == (int)Roles.EngagementTeam
                                && x.IsActive
                                && (jobMemberId == null || x.JobMemberId != jobMemberId))
                    .AnyAsync(cancellationToken);

                if (userHasET && restrictedRoleIds.Contains(roleId))
                {
                    return (false, "A user who is part of Engagement Team (ET) cannot be assigned a restricted role (EP, EL, or EQR).");
                }


                //  Prevent same user as ET multiple times in same job
                if (roleId == (int)Roles.EngagementTeam)
                {
                    var existingEtForUser = await _context.JobMembers
                        .Where(x => x.JobId == jobId
                                    && x.UserId == userId.Value
                                    && x.RoleId == (int)Roles.EngagementTeam
                                    && x.IsActive
                                    && (jobMemberId == null || x.JobMemberId != jobMemberId))
                        .AnyAsync(cancellationToken);

                    if (existingEtForUser)
                    {
                        return (false, "The same user cannot be assigned multiple Engagement Team (ET) roles for the same job.");
                    }
                }
            }


            return (true, null);
        }


        public async Task<(bool isValid, string errorMsg)> ValidateEditTeamMemberAsync(int jobMemberId, int newRoleId, int userId, int jobId, int loggedInUser, CancellationToken cancellationToken)
        {
            var jobMembers = await _context.JobMembers
                .Where(x => x.JobId == jobId && x.IsActive)
                .ToListAsync(cancellationToken);

            //  Team member cannot edit their own role 
            var currentMember = jobMembers.FirstOrDefault(x => x.JobMemberId == jobMemberId);
            if (currentMember == null)
                return (false, MessageEnum.TeamMemberNotFound.GetDescription());

            if (currentMember.UserId == loggedInUser)
                return (false, "You cannot edit your own role.");
            // Only restricted roles need validation
            if (restrictedRoleIds.Contains(newRoleId))
            {
                bool roleTaken = jobMembers
                    .Where(x => x.JobMemberId != jobMemberId)
                    .Any(x => x.RoleId == newRoleId);

                if (roleTaken)
                    return (false, "This role is already assigned to another active team member for this job.");
            }
            // --- Rule 2: EP/EL/EQR → ET conversion check
            if (newRoleId == (int)Roles.EngagementTeam)
            {
                bool allRestrictedActive = restrictedRoleIds
                    .All(roleId => jobMembers.Any(x => x.RoleId == roleId && x.IsActive));

                if (!allRestrictedActive)
                    return (false, "Cannot assign ET role unless EP, EL, and EQR are all active in this job.");

                // Check if the same user already has another active ET role in this job
                bool existingETForUser = jobMembers
                .Any(x => x.JobId == jobId
                && x.UserId == userId
                && x.RoleId == (int)Roles.EngagementTeam
                && x.IsActive
                && x.JobMemberId == jobMemberId);

                if (existingETForUser)
                    return (false, "The same user cannot have multiple active Engagement Team (ET) roles in the same job.");
            }
       
            return (true, string.Empty);
        }



        public async Task<JobMember?> GetJobMemberByIdAsync(int jobMemberId, CancellationToken cancellationToken)
        {
            return await _context.JobMembers.AsNoTracking().FirstOrDefaultAsync(x => x.JobMemberId == jobMemberId, cancellationToken);
        }

        public async Task<(bool isValid, string errorMsg)> ValidateChangeStatusAsync(int jobMemberId, bool isActive, int loggedInUser, CancellationToken ct)
        {
            var jobMember = await GetJobMemberByIdAsync(jobMemberId, ct);
            if (jobMember == null)
            {
                return (false, MessageEnum.TeamMemberNotFound.GetDescription());
            }

            if (jobMember.UserId == loggedInUser)
            {
                return (false, "You cannot edit your own role.");
            }

            var activeJobMembers = await _context.JobMembers
            .Where(x => x.JobId == jobMember.JobId && x.IsActive)
            .ToListAsync(ct);

            //restricted role should not be actively assigned to another user
            var jobMembersInRestrictedRoles = activeJobMembers.Where(x => restrictedRoleIds.Contains(x.RoleId));
            if (jobMembersInRestrictedRoles.Any(x => x.RoleId == jobMember.RoleId))
            {
                return (false, "This role is already assigned to another active team member for this job.");
            }

            //same user must not be assigned 2 active roles
            var allRolesForUser = activeJobMembers.Where(x => x.UserId == jobMember.UserId);
            if (allRolesForUser.Any())
            {
                return (false, "User already has another active role in the job.");
            }

            return (true, string.Empty);
        }

        private async Task<MappingResult> GetMapping(int jobId, int userId, CancellationToken cancellationToken)
        {
            var result = await (
            from jm in _context.JobMembers
            join j in _context.Jobs on jm.JobId equals j.JobId
            join bu in _context.BusinessUnits on j.BusinessUnitId equals bu.BusinessUnitId
            join u in _context.Users on jm.UserId equals u.UserId
            where jm.UserId == userId && jm.JobId == jobId
            select new
            {
                j.ErpJobId,
                BusinessUnitName = bu.Name,
                Email = u.Email
            }
            ).FirstOrDefaultAsync(cancellationToken);
            if (result == null)
                throw new InvalidOperationException("Mapping not found for the given JobId and UserId.");
            var mappingResult = new MappingResult(result.ErpJobId, result.BusinessUnitName, result.Email);
            return mappingResult;
        }

        public record MappingResult(string JobId, string BusinessUnitName, string Email);
        public async Task<string?> GetUserNameByIdAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.Name)   
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}

        
