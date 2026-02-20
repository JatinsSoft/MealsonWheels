namespace WC.Data.Command.Entities
{
    public class TeamAccessActionType
    {
        public int ActionTypeId { get; set; }           // PK
        public string Action { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public string? Description { get; set; }

        // Navigation
        public ICollection<TeamAccessAuditLog> TeamAccessAuditLogs { get; set; } = new List<TeamAccessAuditLog>();
    }




}
