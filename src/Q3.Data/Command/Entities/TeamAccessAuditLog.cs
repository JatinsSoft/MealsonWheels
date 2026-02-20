namespace WC.Data.Command.Entities
{
    public class TeamAccessAuditLog
    {
        public long AuditId { get; set; }                 // PK
        public int JobId {get; set; }     // FK to Jobs
        public int MemberUserId { get; set; }             // The user affected
        public int ActionTypeId { get; set; }             // FK to TeamAccessActionType
        public int PerformedByUserId { get; set; }        // FK to Users
        public int UserRoleId { get; set; }               // FK to UserRole
        public DateTime ActionTimeStamp { get; set; }
        public string? Remarks { get; set; }
        public int JobMemberId { get; set; }

        // Navigation properties
        public TeamAccessActionType ActionType { get; set; } = null!;
        public User PerformedByUser { get; set; } = null!;
        public User MemberUser { get; set; } = null!;
        public Role Role { get; set; } = null!;
        public Job Job { get; set; } = null!;
        public JobMember JobMember { get; set; } = null!;
    }




}
