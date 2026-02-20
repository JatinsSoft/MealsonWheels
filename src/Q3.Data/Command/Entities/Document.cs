namespace WC.Data.Command.Entities
{
    public partial class Document
    {
        public int DocumentId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
        public string? Remark { get; set; }
        public string? FileName { get; set; }
        public string? RelativeFolderUrl { get; set; }
        public int UploadedBy { get; set; }
        public DateTime? UploadedAt { get; set; }
        public bool? IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public virtual User? DeletedByNavigation { get; set; }
        public virtual Job Job { get; set; } = null!;
        public virtual DocumentSection Section { get; set; } = null!;
        public virtual DocumentSubsection? Subsection { get; set; }
        public virtual User UploadedByNavigation { get; set; } = null!;
        public virtual ICollection<DeliverableInterimSectionSignOff> DeliverableInterimSectionSignOffs { get; set; }

    }
}
