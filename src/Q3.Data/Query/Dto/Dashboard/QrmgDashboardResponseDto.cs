namespace WC.Data.Query.Dto.Dashboard
{
    public class QrmgDashboardResponseDto
    {
        public int JobId { get; set; }
        public string JobCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string BusinessUnit { get; set; } = string.Empty;
        public int BusinessUnitId { get; set; }
        public string DmsNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string Solution { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string ErpStatus { get; set; } = string.Empty;
        public string JobStatus { get; set; } = string.Empty;
        public string IsHistoricalJob { get; set; } = string.Empty; 
        public string EngagementPartnerName { get; set; } = string.Empty;
        public bool? IsReopened { get; set; }
    }
}
