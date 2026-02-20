using Microsoft.EntityFrameworkCore;
using WC.Data.Query.Admin;
using WC.Data.Query.Dto.Admin;
using WC.Data.Query.EFContext;
using WC.Data.Query.IRepository;
using WC.Data.Shared.Constants;
using WC.Data.Shared.Enums;
using WC.Shared.DTO.Pagination;
using PaginationInformationDto = WC.Data.Query.Dto.Pagination.PaginationInformationDto;

namespace WC.Data.Query.Repository
{
    public class AdminQueryRepository : IAdminQueryRepository
    {
        private readonly WcEdmsQueriesContext _context;

        public AdminQueryRepository(WcEdmsQueriesContext context)
        {
            _context = context;
        }
        public async Task<List<GuidanceContentDto>> GetGuidanceContentGridListAsync(int? businessUnitId, int? sectionId)
        {
            var query = _context.GuidanceContents
                .Include(g => g.BusinessUnit)
                .AsQueryable();
            if (businessUnitId.HasValue && businessUnitId.Value != AppConstants.NumberConstants.Zero)
                query = query.Where(x => x.BusinessUnitId == businessUnitId.Value);
            if (sectionId.HasValue && sectionId.Value != AppConstants.NumberConstants.Zero)
                query = query.Where(x => x.SectionId == sectionId.Value);
            var result = await query
                .GroupBy(x => new { x.BusinessUnitId, x.BusinessUnit.Name })
                .Select(g => new GuidanceContentDto
                {
                    BusinessUnitID = g.Key.BusinessUnitId,
                    BusinessUnitName = g.Key.Name,
                    CreatedAt = g.Min(x => x.CreatedAt),
                    UpdatedAt = g.Max(x => x.UpdatedAt)
                })
                .ToListAsync();
            return result;
        }

        public async Task<GuidanceContentDto?> GetGuidanceContentByIdAsync(int businessUnitId)
        {
            return await _context.GuidanceContents
                .Include(g => g.BusinessUnit)
                .Where(g => g.BusinessUnitId == businessUnitId)
                .Select(x => new GuidanceContentDto
                {
                    BusinessUnitID = x.BusinessUnitId,
                    BusinessUnitName = x.BusinessUnit.Name,
                    Content = x.Content!
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<UserSearchResultDto>> SearchUsersAsync(int roleId, string? name, string? email, CancellationToken cancellationToken)
        {
            var query = _context.Users.AsQueryable();
          
            if (!string.IsNullOrWhiteSpace(name))
            {
                string searchName = name.ToLower();
                query = query.Where(u =>
                    (u.Name).ToLower().Contains(searchName));
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                string searchEmail = email.ToLower();
                query = query.Where(u => u.Email.ToLower().Contains(searchEmail));
            }
            return await query
                .Select(u => new UserSearchResultDto
                {
                    Name = (u.Name).Trim(),
                    Email = u.Email,
                    UserId = u.UserId
                }).ToListAsync(cancellationToken);
        }


        public async Task<(List<UserRoleListDto> UserList, PaginationInformationDto PaginationInformation)>
        GetUserRolesListAsync(AdminUserListRequestDto requestDto, CancellationToken cancellationToken)
        {
            // Base query with joins
            var query = _context.UserRoles
                .Include(x => x.User)
                .Include(x => x.Role)
            .Select(x => new UserRoleListDto
            {
                Email = x.User.Email,
                Name = x.User.Name.Trim(),
                BusinessUnit = x.BusinessUnitId.HasValue && _context.BusinessUnits.FirstOrDefault(bu => bu.BusinessUnitId == x.BusinessUnitId) != null ?  _context.BusinessUnits.First(bu => bu.BusinessUnitId == x.BusinessUnitId).Name : string.Empty,
                UserType = x.Role != null ? x.Role.RoleMoniker : string.Empty,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                Status = x.IsActive,
                UserRoleId = x.UserRoleId,
                UserId = x.UserId,
                RoleId = x.RoleId
            });


            // Filter by RoleId if specified
            if (requestDto.RoleId.HasValue && requestDto.RoleId > 0)
            {
                query = query.Where(x => x.RoleId == requestDto.RoleId.Value);
            }

            // Filter by Name using LIKE
            if (!string.IsNullOrWhiteSpace(requestDto.Name))
            {
                var pattern = $"%{requestDto.Name.Trim()}%";
                query = query.Where(x => EF.Functions.Like(x.Name, pattern));
            }

            // Count total records (after filters)
            var totalRecords = await query.CountAsync(cancellationToken);

            // Apply pagination
            var (pagedQuery, pagination) = GetPaginationInformation<AdminUserListRequestDto, UserRoleListDto>(
                requestDto, totalRecords, query, requestDto.SortingColumn, requestDto.SortingDirection);

            var userList = await pagedQuery.ToListAsync(cancellationToken);

            return (userList, pagination);
        }


        public async Task<UserRoleViewDto?> GetUserRoleByUserRoleIdAsync(int userRoleId, CancellationToken cancellationToken)
        {
            var query = from ur in _context.UserRoles
                        join u in _context.Users on ur.UserId equals u.UserId
                        join bu in _context.BusinessUnits on ur.BusinessUnitId equals bu.BusinessUnitId into buGroup
                        from bu in buGroup.DefaultIfEmpty()
                        join r in _context.Roles on ur.RoleId equals r.RoleId
                        where ur.UserRoleId == userRoleId
                        select new
                        {
                            ur,
                            User = u,
                            BusinessUnit = bu,
                            Role = r
                        };

            var userData = await query
                .AsNoTracking()
                .Select(x => new UserRoleViewDto
                {
                    UserId = x.User.UserId,
                    Name = x.User.Name,
                    EmailId = x.User.Email,
                    BusinessUnit = x.BusinessUnit != null ? x.BusinessUnit.Name : string.Empty,
                    UserType = x.Role.RoleMoniker,
                    CreatedAt = x.ur.CreatedAt.HasValue ? x.ur.CreatedAt.Value.ToString("dd/MM/yyyy") : string.Empty,
                    UpdatedAt = x.ur.UpdatedAt.HasValue ? x.ur.UpdatedAt.Value.ToString("dd/MM/yyyy") : string.Empty,
                    Status = x.ur.IsActive
                })
                .FirstOrDefaultAsync(cancellationToken);

            return userData;
        }

        static (IQueryable<P> Query, PaginationInformationDto Pagination) GetPaginationInformation<T, P>(T request, int totalRecords, IQueryable<P> query, string sortColumn = "CreatedAt", string sortDirection = "DESC") where T : PaginationRequestDto where P : class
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
