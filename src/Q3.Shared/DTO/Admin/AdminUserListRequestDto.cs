using WC.Shared.DTO.Pagination;

namespace WC.Shared.DTO.Admin
{
        
    public class AdminUserListRequestDto : PaginationInformationDto
    {
        public int? RoleId { get; set; }
        public string? Name { get; set; }
    }
}
