using Microsoft.EntityFrameworkCore;
using WC.Data.Query.Dto.Dashboard;
using WC.Data.Query.Dto.Pagination;
using WC.Data.Query.EFContext;
using WC.Data.Query.IRepository;
using WC.Data.Shared.Enums;
using WC.Shared.DTO.Pagination;

using static WC.Data.Shared.Constants.AppConstants;
using PaginationInformationDto = WC.Data.Query.Dto.Pagination.PaginationInformationDto;

namespace WC.Data.Query.Repository
{
    public  class DashboardQueryRepository : IDashboardQueryRepository
    {
        private readonly WcEdmsQueriesContext _context;
        const int epRoleId = (int)Roles.EngagementPartner; // Engagement Partner role ID
        const int plRoleId = (int)Roles.RiskAndQualityPillarLeader; // Pillar Leader role ID

        public DashboardQueryRepository(WcEdmsQueriesContext context)
        {
            _context = context;
        }

        public async Task<(List<QrmgDashboardResponseDto>, PaginationInformationDto)> GetQrmgDashboardData(QrmgDashboardRequestDto request, CancellationToken ct)
        {
            int totalRecords = 0;

            var query = _context.Jobs
                .Include(x => x.Dmsrepositories)
                .Include(x => x.BusinessUnit)
                .Include(x => x.JobMembers.Where(x => x.RoleId == epRoleId && x.IsActive))  //only include active EP's
                    .ThenInclude(x => x.User)
                .Select(x => new QrmgDashboardResponseDto
                {
                    JobId = x.JobId,
                    JobCode = x.JobCode,
                    ProjectName = x.JobName,
                    ErpStatus = x.Erpstatus,
                    JobStatus = x.StatusNavigation.JobStatusName,
                    BusinessUnitId = x.BusinessUnitId,
                    BusinessUnit = x.BusinessUnit.Name,
                    ClientName = x.ClientName ?? string.Empty,
                    Solution = x.Solution ?? string.Empty,
                    DmsNumber = x.Dmsrepositories.Any() ? (x.Dmsrepositories.First().Dmsnumber ?? string.Empty) : string.Empty,
                    IsHistoricalJob = x.IsHistorical ? "Yes" : "No",
                    EngagementPartnerName = x.JobMembers
                        .Where(jm => jm.RoleId == epRoleId && jm.IsActive && jm.User != null) // make sure User is not null
                        .Select(jm => jm.User.FirstName + " " + jm.User.LastName)
                        .FirstOrDefault() ?? string.Empty,
                    CreatedAt = x.CreatedAt,
                    ModifiedAt = x.UpdatedAt ?? x.CreatedAt,
                    IsReopened = x.IsReopened
                });

            if (request.BusinessUnitId.HasValue && request.BusinessUnitId.Value > NumberConstants.Zero)
                query = query.Where(x => x.BusinessUnitId == request.BusinessUnitId.Value);

            if (!string.IsNullOrEmpty(request.ClientName))
                query = query.Where(x => x.ClientName == request.ClientName);

            if (!string.IsNullOrEmpty(request.Solution))
                query = query.Where(x => x.Solution == request.Solution);

            if (!string.IsNullOrEmpty(request.JobCode))
                query = query.Where(x => x.JobCode == request.JobCode);

            if (!string.IsNullOrEmpty(request.JobName))
                query = query.Where(x => x.ProjectName == request.JobName);

            if (!string.IsNullOrEmpty(request.EngagementPartner))
                query = query.Where(x => x.EngagementPartnerName.Contains(request.EngagementPartner));

            totalRecords = await query.CountAsync(ct);

            var(pagedQuery, pagination) = GetPaginationInformation<QrmgDashboardRequestDto, QrmgDashboardResponseDto>(request, totalRecords, query, request.SortingColumn, request.SortingDirection);

            return (await pagedQuery.ToListAsync(ct), pagination);
        }

        public async Task<(List<EngagementDashboardResponseDto>, PaginationInformationDto)> GetEngagementDashboardData(EngagementDashboardRequestDto request, CancellationToken ct)
        {
            int totalRecords = 0;
            var jobsForLoggedInUser = await _context.JobMembers.Where(x => x.UserId == request.LoggedInUserId && x.RoleId == request.CurrentUserRoleId && x.IsActive).Select(x => x.JobId).Distinct().ToListAsync();

            var query = _context.Jobs
            .Include(j => j.BusinessUnit)
            .Include(j => j.Dmsrepositories)
            .Include(j => j.JobMembers)
            .ThenInclude(jm => jm.User)  // ensure User is loaded
            .Where(j => jobsForLoggedInUser.Contains(j.JobId)
               && (j.Status == (int)JobStatusEnums.Open || j.Status == (int)JobStatusEnums.Close))
            .Select(job => new EngagementDashboardResponseDto
            {
                JobId = job.JobId,
                JobCode = job.JobCode,
                ProjectName = job.JobName,
                JobStatus = job.StatusNavigation.JobStatusName,
                BusinessUnitId = job.BusinessUnitId,
                BusinessUnit = job.BusinessUnit.Name,
                ClientName = job.ClientName ?? string.Empty,
                Solution = job.Solution ?? string.Empty,
                ErpStatus = job.Erpstatus,
                DmsNumber = job.Dmsrepositories
                .OrderByDescending(d => d.CreatedAt)
                .Select(d => d.Dmsnumber)
                .FirstOrDefault() ?? string.Empty,
                
                EngagementPartnerName = job.JobMembers
                    .Where(jm => jm.RoleId == epRoleId && jm.IsActive && jm.User != null) // make sure User is not null
                    .Select(jm => jm.User.FirstName + " " + jm.User.LastName)
                    .FirstOrDefault() ?? string.Empty,
                IsHistoricalJob = job.IsHistorical ? "Yes" : "No",
                CreatedAt = job.CreatedAt,
                ModifiedAt = job.UpdatedAt ?? job.CreatedAt,
                IsReopened = job.IsReopened
            });


            if (!string.IsNullOrEmpty(request.ClientName))
                query = query.Where(x => x.ClientName.ToLower().Contains(request.ClientName.ToLower()));

            if (!string.IsNullOrEmpty(request.JobCode))
                query = query.Where(x => x.JobCode.ToLower().Contains(request.JobCode.ToLower()));

            totalRecords = await query.CountAsync(ct);
            var (pagedQuery, pagination) = GetPaginationInformation<EngagementDashboardRequestDto, EngagementDashboardResponseDto>(request, totalRecords, query, request.SortingColumn, request.SortingDirection);

            return (await pagedQuery.ToListAsync(ct), pagination);
        }

        public async Task<(List<PillarLeaderDashboardResponseDto>, PaginationInformationDto)> GetPillarLeaderDashboardData(PillarLeaderDashboardRequestDto request, CancellationToken ct)
        {
            var userRoles = await _context.UserRoles.Where(x => x.UserId == request.LoggedInUserId && x.RoleId == request.CurrentUserRoleId && x.IsActive).ToListAsync(ct);
            var businessUnitsIdsForUser = userRoles.Select(x => x.BusinessUnitId);

            int totalRecords = 0;
            var query = _context.Jobs.Where(x => businessUnitsIdsForUser.Contains(x.BusinessUnitId)
                 && (x.Status == (int)JobStatusEnums.Open || x.Status == (int)JobStatusEnums.Close)) 
                .Include(x => x.Dmsrepositories)
                .Include(x => x.BusinessUnit)
                .Include(x => x.JobMembers.Where(x => x.RoleId == epRoleId && x.IsActive))  //only include active EP's
                    .ThenInclude(x => x.User)
            .Select(x => new PillarLeaderDashboardResponseDto
            {
                JobId = x.JobId,
                JobCode = x.JobCode,
                ProjectName = x.JobName,
                JobStatus = x.StatusNavigation.JobStatusName,
                BusinessUnitId = x.BusinessUnitId,
                BusinessUnit = x.BusinessUnit.Name,
                ClientName = x.ClientName ?? string.Empty,
                Solution = x.Solution ?? string.Empty,
                CreatedAt = x.CreatedAt,
                ModifiedAt = x.UpdatedAt ?? x.CreatedAt,
                ErpStatus = x.Erpstatus,
                IsHistoricalJob = x.IsHistorical ? "Yes" : "No",
                EngagementPartnerName = x.JobMembers
                    .Where(jm => jm.RoleId == epRoleId && jm.IsActive && jm.User != null) // make sure User is not null
                    .Select(jm => jm.User.FirstName + " " + jm.User.LastName)
                    .FirstOrDefault() ?? string.Empty,
                DmsNumber = x.Dmsrepositories
                                .Select(d => d.Dmsnumber)
                                .FirstOrDefault() ?? string.Empty,
                IsReopened = x.IsReopened
            });

            if (!string.IsNullOrEmpty(request.ClientName))
                query = query.Where(x => x.ClientName.ToLower().Contains(request.ClientName.ToLower()));

            if (!string.IsNullOrEmpty(request.JobCode))
                query = query.Where(x => x.JobCode.ToLower().Contains(request.JobCode.ToLower()));

            if (!string.IsNullOrEmpty(request.EngagementPartner))
                query = query.Where(x => x.EngagementPartnerName.ToLower().Contains(request.EngagementPartner.ToLower()));
            
            if (!string.IsNullOrEmpty(request.Solution))
                query = query.Where(x => x.Solution.ToLower().Contains(request.Solution.ToLower()));

            totalRecords = await query.CountAsync(ct);
            var (pagedQuery, pagination) = GetPaginationInformation<PillarLeaderDashboardRequestDto, PillarLeaderDashboardResponseDto>(request, totalRecords, query, request.SortingColumn, request.SortingDirection);

            return (await pagedQuery.ToListAsync(ct), pagination);
        }

        static (IQueryable<P> Query, PaginationInformationDto Pagination) GetPaginationInformation<T, P>(T request, int totalRecords, IQueryable<P> query,  string sortColumn = "ModifiedAt", string sortDirection = "DESC") where T : PaginationRequestDto where P : class
        {
            // Determine valid sort column (case-insensitive)
            string validColumn = "ModifiedAt";

            if (!string.IsNullOrWhiteSpace(sortColumn))
            {
                var property = typeof(P)
                    .GetProperties()
                    .FirstOrDefault(p => p.Name.Equals(sortColumn, StringComparison.OrdinalIgnoreCase));

                if (property != null)
                {
                    validColumn = property.Name; // use correct case from the entity
                }
                else if (!typeof(P).GetProperties().Any(p => p.Name.Equals("ModifiedAt", StringComparison.OrdinalIgnoreCase)))
                {
                    // fallback if CreatedAt doesn't exist either
                    validColumn = typeof(P).GetProperties().First().Name; // just pick first property to avoid runtime error
                }
            }

            // Determine sort direction (default DESC)
            bool isDescending = string.IsNullOrEmpty(sortDirection)
                || sortDirection.Equals("DESC", StringComparison.OrdinalIgnoreCase);

            // Dynamic ordering using EF.Property for runtime property names
            IQueryable<P> orderedQuery = isDescending
                ? query.OrderByDescending(e => EF.Property<object>(e, validColumn))
                : query.OrderBy(e => EF.Property<object>(e, validColumn));

            // Apply pagination
            orderedQuery = orderedQuery
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);

            // Build pagination info
            var pagination = new PaginationInformationDto
            {
                TotalCount = totalRecords,
                CurrentPage = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((float)totalRecords / request.PageSize)
            };

            return (orderedQuery, pagination);
        }


        public async Task<(List<ArchiveDashboardResponseDto>, PaginationInformationDto)> GetArchiveDashboardData(ArchiveDashboardRequestDto request, CancellationToken ct)
        
        {
             int totalRecords = 0;

            var jobsQuery = _context.Jobs
                .Include(j => j.BusinessUnit)
                .Include(j => j.JobReopenRequests)
                .Include(j => j.Dmsrepositories)
                .Include(j => j.JobMembers).ThenInclude(jm => jm.User)
                .Where(j => j.Status == (int)JobStatusEnums.Archive);

            var memberBasedRoles = new[]
            {
                (int)Roles.EngagementLeader,
                (int)Roles.EngagementPartner,
                (int)Roles.EngagementQualityReviewer,
                (int)Roles.EngagementTeam
            };

            if (request.CurrentUserRoleId.GetValueOrDefault() > NumberConstants.Zero && request.CurrentUserRoleId.GetValueOrDefault() == (int)Roles.RiskAndQualityPillarLeader)
            {
                var userRoles = await _context.UserRoles.Where(x => x.UserId == request.LoggedInUserId && x.RoleId == request.CurrentUserRoleId && x.IsActive).ToListAsync(ct);
                var businessUnitsIdsForUser = userRoles.Select(x => x.BusinessUnitId);

                jobsQuery = jobsQuery.Where(x =>
                    businessUnitsIdsForUser.Contains(x.BusinessUnitId) &&
                    (
                        // Case 1: never rejected, at least one reopen req raised 
                        (x.JobReopenRequests.Any(r => r.JobReopenActionTypeId == (int)JobReopenActionTypeEnum.RequestRaised) &&
                         ! x.JobReopenRequests.Any(r => r.JobReopenActionTypeId == (int)JobReopenActionTypeEnum.RequestRejected))
                        ||
                        // Case 2: Same Job reopened again 
                        (x.JobReopenRequests.OrderByDescending(r => r.CreatedAt)
                                            .FirstOrDefault().JobReopenActionTypeId == (int)JobReopenActionTypeEnum.RequestRaised)
                    )
                );
            }
            else if (request.CurrentUserRoleId.GetValueOrDefault() > NumberConstants.Zero && memberBasedRoles.Contains(request.CurrentUserRoleId.Value))
            {
                jobsQuery = jobsQuery.Where(j => j.JobMembers.Any(jm => jm.UserId == request.LoggedInUserId && jm.RoleId == request.CurrentUserRoleId && jm.IsActive));
            }

            var query = jobsQuery.Select(job => new ArchiveDashboardResponseDto
            {
                JobId = job.JobId,
                JobCode = job.JobCode,
                ProjectName = job.JobName,
                BusinessUnit = job.BusinessUnit.Name,
                ClientName = job.ClientName ?? string.Empty,
                Solutions = job.Solution ?? string.Empty,

                DmsNumber = job.Dmsrepositories
                        .OrderByDescending(d => d.CreatedAt)
                        .Select(d => d.Dmsnumber)
                        .FirstOrDefault() ?? string.Empty,

                ArchivedAt = job.Dmsrepositories
                        .OrderByDescending(d => d.CreatedAt)
                        .Select(d => d.ArchivedAt)
                        .FirstOrDefault(),

                EngagementPartner = job.JobMembers
                        .Where(jm => jm.RoleId == epRoleId && jm.IsActive && jm.User != null)
                        .Select(jm => jm.User.FirstName + " " + jm.User.LastName)
                        .FirstOrDefault() ?? string.Empty,

                JobStatus = job.StatusNavigation.JobStatusName,
                ErpStatus = job.Erpstatus,
                IsHistoricalJob = job.IsHistorical ? "Yes" : "No",

                CreatedAt = job.CreatedAt,
                ModifiedAt = job.UpdatedAt ?? job.CreatedAt,
                IsReopened = job.IsReopened,
                IsReopenRequestSent = job.JobReopenRequests.OrderByDescending(x => x.CreatedAt).Any() && job.JobReopenRequests.OrderByDescending(x => x.CreatedAt).First().JobReopenActionTypeId == (int)JobReopenActionTypeEnum.RequestRaised,
                ReopenRequestStatus = job.JobReopenRequests.Any() ? job.JobReopenRequests.OrderByDescending(x => x.CreatedAt).First().JobReopenActionTypeId : null,
                ReopenReason = job.JobReopenRequests.Any() ? job.JobReopenRequests.OrderByDescending(x => x.CreatedAt).First().ReopenReason : string.Empty,
                RejectionReason = job.JobReopenRequests.Any()? job.JobReopenRequests.OrderByDescending(x => x.CreatedAt).First().RejectionReason: string.Empty,
            });

            if (!string.IsNullOrEmpty(request.ClientName))
                query = query.Where(x => x.ClientName.ToLower().Contains(request.ClientName.ToLower()));

            if (!string.IsNullOrEmpty(request.JobCode))
                query = query.Where(x => x.JobCode.ToLower().Contains(request.JobCode.ToLower()));

            if (!string.IsNullOrEmpty(request.EngagementPartner))
                query = query.Where(x => x.EngagementPartner.ToLower().Contains(request.EngagementPartner.ToLower()));

            if (!string.IsNullOrEmpty(request.Solution))
                query = query.Where(x => x.Solutions.ToLower().Contains(request.Solution.ToLower()));

            totalRecords = await query.CountAsync(ct);

            var (pagedQuery, pagination) = GetPaginationInformation<ArchiveDashboardRequestDto, ArchiveDashboardResponseDto>(request, totalRecords, query, request.SortingColumn, request.SortingDirection);

            return (await pagedQuery.ToListAsync(ct), pagination);

        }

    }
}
