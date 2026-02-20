namespace WC.Data.Command.Entities
{
    public partial class JobSectionMapping
    {
        public int JobSectionId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public string RelativeUrlForUpload { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? CreatedAt { get; set; }

        public virtual Job Job { get; set; } = null!;
        public virtual DocumentSection Section { get; set; } = null!;
    }
}
