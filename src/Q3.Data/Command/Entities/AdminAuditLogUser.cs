using WC.Data.Command.Entities.Abstractions;

namespace WC.Data.Command.Entities
{
    public partial class AdminAuditLogUser : BaseEntity
    {
        public long AdminAuditLogId { get; set; }
        public int? BusinessUnitId { get; set; }
        public int MemberUserId { get; set; }
        public int ActionTypeId { get; set; }
        public int PerformedByUserId { get; set; }
        public int? MemberRoleId { get; set; }
        public string? Remarks { get; set; }
       

        // ==============================
        // Navigation Properties
        // ==============================
        public virtual BusinessUnit? BusinessUnit { get; set; }
        public virtual User MemberUser { get; set; } = null!;
        public virtual AdminAuditLogUsersActionType ActionType { get; set; } = null!;
        public virtual User PerformedByUser { get; set; } = null!;
        public virtual Role? Role { get; set; }
        
    }

}
