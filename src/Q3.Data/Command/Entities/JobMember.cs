using WC.Data.Query.Entities;

namespace WC.Data.Command.Entities
{
    public partial class JobMember
    {
        public JobMember()
        {
            TeamAccessAuditLogs = new HashSet<TeamAccessAuditLog>();
        }

        public int JobMemberId { get; set; }
        public int JobId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public int? BusinessUnitId { get; set; }
        public string? Remark { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual Job Job { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;
        public virtual User User { get; set; } = null!;

        public virtual ICollection<TeamAccessAuditLog> TeamAccessAuditLogs { get; set; }
    }
}
