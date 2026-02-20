using WC.Shared.DTO.Pagination;

namespace WC.Data.Query.Dto.Admin
{
    public class AdminUserListRequestDto : PaginationRequestDto
    {
        public int? RoleId { get; set; }
        public string? Name { get; set; }
    }
}
