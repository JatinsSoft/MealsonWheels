
namespace WC.Data.Command.Entities
{
    public partial class JobStatusHistoryAuditLog
    {
        public int JobStatusHistoryAuditLogId { get; set; }
        public int JobId { get; set; }
        public int JobStatusId { get; set; }
        public int PerformedByUserId { get; set; }
        public string Remark { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public int RoleId { get; set; }
        public int? ReopenedApprovalBy { get; set; }

        // ---------- Navigation Properties ----------
        public virtual Job Job { get; set; } = null!;
        public virtual JobStatus JobStatus { get; set; } = null!;
    }
}

