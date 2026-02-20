namespace WC.Shared.DTO.Dashboard
{
    public class EngagementDashboardResponseDto
    {
        public int JobId { get; set; }
        public string JobCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string BusinessUnit { get; set; } = string.Empty;
        public string DmsNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string Solution { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string EngagementPartnerName { get; set; } = string.Empty;
        public string JobStatus { get; set; } = string.Empty;
        public string ErpStatus { get; set; } = string.Empty;
        public string IsHistoricalJob { get; set; } = string.Empty;
        public bool? IsReopened { get; set; }
    }
}
