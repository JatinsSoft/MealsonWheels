namespace WC.Data.Command.Entities
{
    public partial class GuidanceContent
    {
        public int GuidanceId { get; set; }
        public int BusinessUnitId { get; set; }
        public int SectionId { get; set; }
        public string? Content { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual BusinessUnit BusinessUnit { get; set; } = null!;
        public virtual User CreatedByNavigation { get; set; } = null!;
        public virtual DocumentSection Section { get; set; } = null!;
        public virtual User UpdatedByNavigation { get; set; } = null!;
    }
}
