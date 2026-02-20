using WC.Shared.DTO.Pagination;

namespace WC.Data.Query.Dto.Dashboard
{
    public class QrmgDashboardRequestDto : PaginationRequestDto
    {
        public int? BusinessUnitId { get; set; }
        public string? JobCode { get; set; }
        public string? JobName { get; set; }
        public string? ClientName { get; set; }
        public string? EngagementPartner { get; set; }
        public string? Solution { get; set; }
    }
}
