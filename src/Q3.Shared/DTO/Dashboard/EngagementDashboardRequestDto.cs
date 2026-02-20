using WC.Shared.DTO.Pagination;

namespace WC.Shared.DTO.Dashboard
{
    public class EngagementDashboardRequestDto : PaginationInformationDto
    {
        public string? JobCode { get; set; }
        public string? ClientName { get; set; }
    }
}
