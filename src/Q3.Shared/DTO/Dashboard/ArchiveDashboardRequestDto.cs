using WC.Shared.DTO.Pagination;
namespace WC.Shared.DTO.Dashboard
{
    public class ArchiveDashboardRequestDto : PaginationInformationDto
    {
        public string? JobCode { get; set; }
        public string? EngagementPartner { get; set; }
        public string? ClientName { get; set; }
        public string? Solution { get; set; }
    }


}
