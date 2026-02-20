
namespace WC.Data.Command.Entities
{
    public partial class ArchivedJobReopenRequestAuditLog
    {
        public int AuditLogId { get; set; }
        public int JobId { get; set; }
        public int PerformedByUserId { get; set; }
        public string Remark { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public int RoleId { get; set; }

        // ---------- Navigation Properties ----------
        public virtual Job Job { get; set; } = null!;
    }
}
