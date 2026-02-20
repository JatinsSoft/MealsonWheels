namespace WC.Data.Query.Dto.Dashboard
{
    public class ArchiveDashboardResponseDto
    {
        public int JobId { get; set; }
        public string JobCode { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public string BusinessUnit { get; set; } = string.Empty;
        public string DmsNumber { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string Solutions { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public DateTime? ArchivedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string EngagementPartner { get; set; } = string.Empty;
        public string JobStatus { get; set; } = string.Empty;
        public string ErpStatus { get; set; }
        public string IsHistoricalJob { get; set; } = string.Empty;
        public bool? IsReopened { get; set; }
        public bool? IsReopenRequestSent { get; set; }
        public int? ReopenRequestStatus { get; set; }
        public string? ReopenReason { get; set; }
        public string? RejectionReason { get; set; }
    
    }

}
