namespace WC.Data.Command.Entities
{
    public class AuditActionType
    {
        public int ActionTypeId { get; set; }           // PK
        public string Action { get; set; } = null!;    // e.g., Upload, Update, Delete
        public bool IsActive { get; set; } = true;
        public string? Description { get; set; }

        // Navigation
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }




}
