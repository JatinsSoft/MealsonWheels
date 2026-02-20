using Microsoft.EntityFrameworkCore;
using WC.Data.Command.EFContext;
using WC.Data.Command.IRepository;
using WC.Data.Query.DTO;
using WC.Data.Shared.Enums;
using static WC.Data.Shared.Constants.AppConstants;
using UserRole = WC.Data.Command.Entities.UserRole;

namespace WC.Data.Command.Repository
{
    public class AdminCommandRepository : IAdminCommandRepository
    {
        private readonly WcEdmsCommandContext _context;
        
        public AdminCommandRepository(WcEdmsCommandContext context)
        {
            _context = context;
        }

        public async Task<(int RowsAffected, List<(int SectionId, string PreContent)> AuditList)> UpdateGuidanceContentByBusinessUnitAsync(int businessUnitId, string content, int userId)
        {
            var records = await _context.GuidanceContents
                .Where(x => x.BusinessUnitId == businessUnitId)
                .ToListAsync();

            if (!records.Any())
                return (RowsAffected: 0, AuditList: new List<(int SectionId, string PreContent)>());

            var auditList = new List<(int SectionId, string PreContent)>();

            foreach (var record in records)
            {
                auditList.Add((SectionId: record.SectionId, PreContent: record.Content));
                record.Content = content;
                record.UpdatedBy = userId;
                record.UpdatedAt = DateTime.Now;
                _context.Entry(record).State = EntityState.Modified;
            }

            var rows = await _context.SaveChangesAsync();

            return (RowsAffected: rows, AuditList: auditList);
        }


        public async Task<(int, bool IsCreated, ChangeStatusInput assigned, int currentAccessLevel, List<BusinessUnits> Bu)> SaveOrUpdateUserWithRoleAsync(int userId, int? userRoleId, int? roleId, int? businessUnitId, int? loginUserId, CancellationToken cancellationToken)
        {
            var status = false;
            var currentAccessLevel = 0;
            var buWrap = new List<BusinessUnits>();
            var asignedJobs = await GetAssignedJobs(userId, cancellationToken);

            var allJobs = await GetAllJobs(cancellationToken);

            var existingBu = await _context.UserRoles
                .Join(_context.BusinessUnits,
                    ur => ur.BusinessUnitId,
                    bu => bu.BusinessUnitId,
                    (ur, bu) => new { ur, bu })
                .Where(x => x.ur.UserRoleId == userRoleId && x.ur.UserId == userId)
                .Select(ur => new { ur.bu.Name, ur.bu.BusinessUnitId })
                .FirstOrDefaultAsync(cancellationToken);

            var newBu = await _context.BusinessUnits
                .Where(bux => bux.BusinessUnitId == businessUnitId)
                .Select(bux => new { bux.Name, bux.BusinessUnitId })
                .FirstOrDefaultAsync(cancellationToken);

            if (existingBu != null && newBu != null)
            {
                buWrap = new List<BusinessUnits>
                {
                    new BusinessUnits
                    {
                        BusinessUnitId = existingBu.BusinessUnitId,
                        BusinessUnitName = existingBu.Name
                    },
                    new BusinessUnits
                    {
                        BusinessUnitId = newBu.BusinessUnitId,
                        BusinessUnitName = newBu.Name
                    }
                };
            }
            

            var userEmail = await GetUserEmail(userId, cancellationToken);

            if (userRoleId.GetValueOrDefault() > NumberConstants.Zero) //update user role
            {
                var userRole = await _context.UserRoles.FirstOrDefaultAsync(x => x.UserRoleId == userRoleId.GetValueOrDefault(), cancellationToken);
                currentAccessLevel = userRole != null ? userRole.RoleId : 0;
                if (userRole != null)
                {
                    userRole.RoleId = roleId.GetValueOrDefault();
                    userRole.BusinessUnitId = businessUnitId;
                    userRole.IsActive = true;
                    userRole.UpdatedBy = loginUserId.GetValueOrDefault();
                    userRole.UpdatedAt = DateTime.Now;
                    _context.UserRoles.Update(userRole);

                    await _context.SaveChangesAsync(cancellationToken);
                }
                status = false;
                
            }
            else  // add user role
            {
                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId.GetValueOrDefault(),
                    BusinessUnitId = businessUnitId,
                    IsActive = true,
                    CreatedBy = loginUserId.GetValueOrDefault(),
                    CreatedAt = DateTime.Now,
                    UpdatedBy = loginUserId.GetValueOrDefault(),
                    UpdatedAt = DateTime.Now
                };

                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync(cancellationToken);
                if (newBu != null && buWrap.Count == 0)
                {
                   buWrap = new List<BusinessUnits>
                   {
                       new BusinessUnits
                       {
                           BusinessUnitId = newBu.BusinessUnitId,
                           BusinessUnitName = newBu.Name

                       }
                   };
                }
                currentAccessLevel = userRole != null ? userRole.RoleId : 0;
                status = true;
            }
            
            ChangeStatusInput input = new ChangeStatusInput(existingBu?.Name ?? string.Empty, userEmail ?? string.Empty);
            return (1, status, input, currentAccessLevel, buWrap);
                
        }

        public async Task<(int RowsAffected, UserRole UserRole, ChangeStatusInput assigned)> ChangeUserStatusAsync(int userRoleId, bool isActive, int loginUserId, int userId, CancellationToken cancellationToken)
        {
            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(u => u.UserRoleId == userRoleId,cancellationToken);

            var userEmail = await GetUserEmail(userId, cancellationToken);
            var bU = await (
                from ur in _context.UserRoles
                join bu in _context.BusinessUnits
                on ur.BusinessUnitId equals bu.BusinessUnitId
                where ur.UserRoleId == userRoleId
                select bu.Name
            ).FirstOrDefaultAsync(cancellationToken);


            ChangeStatusInput input = new ChangeStatusInput(bU,userEmail ?? string.Empty);

            if (userRole == null)
                return (0, new UserRole(),new ChangeStatusInput(string.Empty, string.Empty));

            userRole.IsActive = isActive;
            userRole.UpdatedBy = loginUserId;
            userRole.UpdatedAt = DateTime.Now;

            _context.UserRoles.Update(userRole);
            
            return (await _context.SaveChangesAsync(cancellationToken), userRole, input);
        }

        #region ===== PRIVATE METHODS =====

        private async Task<string> GetUserEmail(int userId, CancellationToken cancellationToken)
        {
            var userEmail = await _context.Users
               .Where(u => u.UserId == userId)
               .Select(u => u.Email)
               .FirstOrDefaultAsync(cancellationToken);
            return userEmail ?? string.Empty;
        }

        private async Task<List<JobAccessRecord>> GetAssignedJobs(int userId, CancellationToken cancellationToken)
        {
            var asignedJobs = await _context.JobMembers
            .Where(jm => jm.UserId == userId && jm.IsActive)
            .Join(_context.Jobs,
                jm => jm.JobId,
                j => j.JobId,
                (jm, j) => new { jm, j })
            .Join(_context.BusinessUnits,
                combined => combined.jm.BusinessUnitId,
                bu => bu.BusinessUnitId,
                (combined, bu) => new JobAccessRecord(
                    combined.j.JobCode,
                    bu.Name
                ))
            .Distinct()
            .ToListAsync(cancellationToken);
            return asignedJobs;
        }

        private async Task<List<JobAccessRecord>> GetAllJobs(CancellationToken cancellationToken)
        {
            var allJobs = await _context.JobMembers
            .Join(_context.Jobs,
                jm => jm.JobId,
                j => j.JobId,
                (jm, j) => new { jm, j })
            .Join(_context.BusinessUnits,
                combined => combined.jm.BusinessUnitId,
                bu => bu.BusinessUnitId,
                (combined, bu) => new JobAccessRecord(
                    combined.j.JobCode,
                    bu.Name
                ))
            .Distinct()
            .ToListAsync(cancellationToken);
            return allJobs;
        }

        #endregion

        #region Validation Methods

        public async Task<(bool isValid, string errorMsg)> ValidateAddEditUserAsync(int loggedInUserId, int targetUserId, int? userRoleId, int roleId, int? businessUnitId, CancellationToken cancellationToken)
        {
            // Rule 1: Self-management restriction
            if (loggedInUserId == targetUserId)
                return (false, "You cannot change your own role.");

            // Fetch all active roles for this user and role
            var activeRoles = await _context.UserRoles
                .Where(ur => ur.UserId == targetUserId && ur.RoleId == roleId && ur.IsActive)
                .ToListAsync(cancellationToken);

            // Editing scenario: prevent duplicate active role for same BU
            if (userRoleId.HasValue && roleId != (int)Roles.RiskAndQualityPillarLeader)
            {
                var currentRole = activeRoles.FirstOrDefault(ur => ur.UserRoleId == userRoleId.Value);
                if (currentRole != null && currentRole.BusinessUnitId == businessUnitId)
                    return (false, "User already has this active role in this Business Unit.");

                if (activeRoles.Any(ur => ur.UserRoleId != userRoleId))
                    return  (false, "User already has this active role.");
            }
            else
            {
                // Adding scenario: prevent multiple active roles
                if (activeRoles.Any() && roleId != (int)Roles.RiskAndQualityPillarLeader)
                    return (false, "User already has this active role.");
               
            }

            // RNQ-specific validations
            if (roleId == (int)Roles.RiskAndQualityPillarLeader && !businessUnitId.HasValue)
            {
                return (false, "Business Unit is required for RNQ/QRMQ roles.");
            }


            return (true, string.Empty);
        }

        public async Task<(bool isValid, string errorMsg)> ValidateChangeUserStatusAsync(int loggedInUserId, int targetUserId, int userRoleId, bool isActive, CancellationToken cancellationToken)
        {
            // 1️ Self-management restriction
            if (loggedInUserId == targetUserId)
            {
                bool isAdmin = await _context.UserRoles
                    .AnyAsync(ur =>
                        ur.UserId == loggedInUserId &&
                        ur.RoleId == (int)Roles.Administrator &&
                        ur.IsActive,
                        cancellationToken);

                if (!isAdmin)
                    return (false, "You cannot change your own status.");
            }


            // 2️ Fetch the user role
            var userRole = await _context.UserRoles
                .AsNoTracking()
                .FirstOrDefaultAsync(ur => ur.UserRoleId == userRoleId, cancellationToken);

            if (userRole == null)
                return (false, "User role not found.");

            // 3️ Only validate if activating the role
            if (!isActive)
                return (true, string.Empty);

            // 4️ RNQ-specific validations
            if (userRole.RoleId == (int)Roles.RiskAndQualityPillarLeader && !userRole.BusinessUnitId.HasValue)
            {
                    return (false, "Business Unit is required for RNQ/QRMQ roles.");

            }

            return (true, string.Empty);
        }


        /// <summary>
        /// Checks if the user already has an active role with the same RoleId
        /// </summary>
        public async Task<bool> HasActiveRoleAsync(int userId, int roleId, int? userRoleId, CancellationToken cancellationToken)
        {
            return await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userId &&
                                ur.RoleId == roleId &&
                                ur.IsActive &&
                                (!userRoleId.HasValue || ur.UserRoleId != userRoleId),
                                cancellationToken);
        }

        /// <summary>
        /// Gets the active RNQ (Tier 1 user) for a given BU
        /// </summary>
        public async Task<UserRole?> GetActiveRNQByBusinessUnitAsync(int businessUnitId, CancellationToken cancellationToken)
        {
            return await _context.UserRoles
                .Include(ur => ur.User)
                .FirstOrDefaultAsync(ur => ur.BusinessUnitId == businessUnitId &&
                                           ur.IsActive &&
                                          ur.RoleId == (int)Roles.RiskAndQualityPillarLeader,
                    cancellationToken);
        }

        /// <summary>
        /// Gets active RNQ roles for a specific user (checks if user is RNQ in any BU)
        /// </summary>
        public async Task<UserRole?> GetActiveRNQForUserAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId &&
                                           ur.IsActive &&
                                          ur.RoleId == (int)Roles.RiskAndQualityPillarLeader,

                    cancellationToken);
        }


        #endregion
    }

    public record BusinessUnits
    {
        public string BusinessUnitName { get; set; }
        public int BusinessUnitId { get; set; }
    }
}
