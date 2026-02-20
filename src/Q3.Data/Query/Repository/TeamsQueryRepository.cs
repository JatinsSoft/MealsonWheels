using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using WC.Data.DTO.Job;
using WC.Data.Query.Dto.Pagination;
using WC.Data.Query.Dto.Team;
using WC.Data.Query.EFContext;
using WC.Data.Query.IRepository;


namespace WC.Data.Query.Repository
{
    public class TeamsQueryRepository : ITeamsQueryRepository
    {
        private readonly WcEdmsQueriesContext _context;
        public TeamsQueryRepository(WcEdmsQueriesContext context)
        {
            _context = context;
        }

        public async Task<(List<JobMemberDto> MembersList, PaginationInformationDto Pagination)>
        GetJobMembersByJobIdAsync(GetJobMembersRequestDto membersRequestDto, CancellationToken cancellationToken)
        {
            var query = from jm in _context.JobMembers
                        join u in _context.Users on jm.UserId equals u.UserId
                        join r in _context.Roles on jm.RoleId equals r.RoleId
                        where jm.JobId == membersRequestDto.JobId
                        orderby jm.JobMemberId
                        select new JobMemberDto
                        {
                            JobMemberId = jm.JobMemberId,
                            Name = u.FirstName + " " + u.LastName,
                            Designation = r.RoleName,
                            CreatedAt = jm.CreatedAt,
                            Status = jm.IsActive ? "Active" : "Inactive"
                        };

            int totalRecords = await query.CountAsync(cancellationToken);

            var (pagedQuery, pagination) = GetPaginationInformation<GetJobMembersRequestDto, JobMemberDto>(
                membersRequestDto, totalRecords, query, membersRequestDto.SortingColumn, membersRequestDto.SortingDirection);

            var dtoList = await pagedQuery.ToListAsync(cancellationToken);

            return (dtoList, pagination);
        }



        public async Task<List<TeamActionHistoryResponse>> GetActionHistory(int jobMemberId, CancellationToken cancellationToken)
        {
            var result = await _context.TeamAccessAuditLogs
            .Where(a =>
                a.JobMemberId == jobMemberId)
            .Join(
                _context.Users,
                audit => audit.MemberUserId,
                user => user.UserId,
                (audit, user) => new { audit, user }
            )
            .Join(
                _context.Roles,
                au => au.audit.UserRoleId,
                role => role.RoleId,
                (au, role) => new TeamActionHistoryResponse
                {
                    CreatedAt = au.audit.ActionTimeStamp,    // or ActionDateTime, whichever column
                    Remarks = au.audit.Remarks,
                    Designation = role.RoleName
                }
            )
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
            return result;
        }


        public async Task<GetJobMemberDetailsResponseDto?> GetJobMemberDetailsAsync(int jobMemberId, CancellationToken ct)
        {
            return await _context.JobMembers
            .Join(_context.Jobs,
                jmem => jmem.JobId,
                job => job.JobId,
                (jmem, job) => new { jmem, job }) // join result
            .Where(x => x.jmem.JobMemberId == jobMemberId)
            .Select(x => new GetJobMemberDetailsResponseDto
            {
                FullName = x.jmem.User.Name,
                Email = x.jmem.User.Email,
                Designation = x.jmem.RoleId,
                Remark = x.jmem.Remark,
                JobCode = x.job.JobCode
            })
            .FirstOrDefaultAsync(ct);

        }


        static (IQueryable<P> Query, PaginationInformationDto Pagination) GetPaginationInformation<T, P>(T request, int totalRecords, IQueryable<P> query, string sortColumn = "CreatedAt", string sortDirection = "DESC") where T : WC.Shared.DTO.Pagination.PaginationRequestDto where P : class
        {
            // Determine valid sort column (case-insensitive)
            string validColumn = "CreatedAt";

            if (!string.IsNullOrWhiteSpace(sortColumn))
            {
                var property = typeof(P)
                    .GetProperties()
                    .FirstOrDefault(p => p.Name.Equals(sortColumn, StringComparison.OrdinalIgnoreCase));

                if (property != null)
                {
                    validColumn = property.Name; // use correct case from the entity
                }
                else if (!typeof(P).GetProperties().Any(p => p.Name.Equals("CreatedAt", StringComparison.OrdinalIgnoreCase)))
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
    }


}
