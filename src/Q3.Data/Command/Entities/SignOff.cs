namespace WC.Data.Command.Entities
{
    public partial class SignOff
    {
        public int SignOffId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int SignedBy { get; set; }
        public int RoleId { get; set; }
        public DateTime? SignedAt { get; set; }
        public string? Type { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual Job Job { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;
        public virtual DocumentSection Section { get; set; } = null!;
        public virtual User SignedByNavigation { get; set; } = null!;
    }
}
