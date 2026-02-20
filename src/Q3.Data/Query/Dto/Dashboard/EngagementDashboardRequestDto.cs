using WC.Shared.DTO.Pagination;

namespace WC.Data.Query.Dto.Dashboard
{
    public class EngagementDashboardRequestDto : PaginationRequestDto
    {
        public string? JobCode { get; set; }
        public string? ClientName { get; set; }
        public int LoggedInUserId { get; set; }
        public int CurrentUserRoleId { get; set; }
    }
}
