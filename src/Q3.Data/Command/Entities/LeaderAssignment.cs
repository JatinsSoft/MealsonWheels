namespace WC.Data.Command.Entities
{
    public partial class LeaderAssignment
    {
        public int LeaderAssignmentId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int? BusinessUnitId { get; set; }
        public int AssignedBy { get; set; }
        public DateTime? AssignedAt { get; set; }

        public virtual User AssignedByNavigation { get; set; } = null!;
        public virtual BusinessUnit? BusinessUnit { get; set; }
        public virtual Role Role { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
