
namespace WC.Data.Command.Entities
{
    public class JobReopenRequest
    {
        public int JobReopenRequestId { get; set; }
        public int JobId { get; set; }
        public string ReopenReason { get; set; } = null!;
        public short JobReopenActionTypeId { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int CreatedByRoleId { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedBy { get; set; }

        // ---------- Navigation Properties ----------
        public virtual Job Job { get; set; } = null!;
        public virtual JobReopenActionTypes JobReopenActionTypes { get; set; } = null!;
    }

}
