using WC.Data.Query.Admin;
using WC.Data.Query.Dto.Admin;
using WC.Data.Query.Dto.Pagination;

namespace WC.Data.Query.IRepository
{
    public interface IAdminQueryRepository
    {
        Task<List<GuidanceContentDto>> GetGuidanceContentGridListAsync(int? businessUnitId, int? sectionId);
        Task<GuidanceContentDto?> GetGuidanceContentByIdAsync(int businessUnitId);
        Task<List<UserSearchResultDto>> SearchUsersAsync(int roleId, string? name, string? email, CancellationToken cancellationToken);
        Task<(List<UserRoleListDto> UserList, PaginationInformationDto PaginationInformation)> GetUserRolesListAsync(AdminUserListRequestDto request, CancellationToken cancellationToken);
        Task<UserRoleViewDto?> GetUserRoleByUserRoleIdAsync(int userRoleId, CancellationToken cancellationToken);
    }
}
