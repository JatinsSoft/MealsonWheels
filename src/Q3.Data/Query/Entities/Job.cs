using WC.Data.Command.Entities;

namespace WC.Data.Query.Entities
{
    public partial class Job
    {
        public Job()
        {
            Comments = new HashSet<Comment>();
            Dmsrepositories = new HashSet<Dmsrepository>();
            Documents = new HashSet<Document>();
            JobMembers = new HashSet<JobMember>();
            JobSectionMappings = new HashSet<JobSectionMapping>();
            SignOffs = new HashSet<SignOff>();
            TeamAccessAuditLogs = new HashSet<TeamAccessAuditLog>();
            JobReopenRequests = new HashSet<JobReopenRequest>();
            JobStatusHistoryAuditLogs = new HashSet<JobStatusHistoryAuditLog>();
            ArchivedJobReopenRequestAuditLogs = new HashSet<ArchivedJobReopenRequestAuditLog>();
        }

        public int JobId { get; set; }
        public string? ErpJobId { get; set; }
        public string JobCode { get; set; } = null!;
        public string JobName { get; set; } = null!;
        public int BusinessUnitId { get; set; }
        public string? ClientName { get; set; }
        public DateTime? DraftDeliverableDate { get; set; }
        public DateTime? FinalDeliverableDate { get; set; }
        public string? Solution { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Erpstatus { get; set; } = null!;
        public int Status { get; set; }
        public bool IsHistorical { get; set; }
        public string? Offering { get; set; }
        public  decimal? BudgetedHours { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EnquiryNumber { get; set; }
        public int? JobFee { get; set; }
        public decimal? ActualHours { get; set; }
        public bool? IsSharepointStructureCreated { get; set; }
        public bool? IsReopened { get; set; }
        public string? Location { get; set; }
        public decimal? InterimBilling { get; set; }
        public decimal? FinalBilling { get; set; }

        public virtual BusinessUnit BusinessUnit { get; set; } = null!;
        public virtual JobStatus StatusNavigation { get; set; } = null!;
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Dmsrepository> Dmsrepositories { get; set; }
        public virtual ICollection<Document> Documents { get; set; }
        public virtual ICollection<JobMember> JobMembers { get; set; }
        public virtual ICollection<JobSectionMapping> JobSectionMappings { get; set; }
        public virtual ICollection<SignOff> SignOffs { get; set; }
        public virtual ICollection<TeamAccessAuditLog> TeamAccessAuditLogs { get; set; }
        public virtual ICollection<JobReopenRequest> JobReopenRequests { get; set; } = new HashSet<JobReopenRequest>();
        public virtual ICollection<JobStatusHistoryAuditLog> JobStatusHistoryAuditLogs { get; set; }
        public virtual ICollection<ArchivedJobReopenRequestAuditLog> ArchivedJobReopenRequestAuditLogs { get; set; }
        public virtual ICollection<DeliverableInterimSectionSignOff> DeliverableInterimSectionSignOffs { get; set; }

    }
}
