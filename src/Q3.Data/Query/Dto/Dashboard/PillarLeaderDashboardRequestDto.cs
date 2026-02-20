using WC.Shared.DTO.Pagination;

namespace WC.Data.Query.Dto.Dashboard
{
    public class PillarLeaderDashboardRequestDto : PaginationRequestDto
    {
        public string? JobCode { get; set; }
        public string? ClientName { get; set; }
        public string? EngagementPartner { get; set; }
        public string? Solution { get; set; }
        public int LoggedInUserId { get; set; }
        public int CurrentUserRoleId { get; set; }
    }
}
