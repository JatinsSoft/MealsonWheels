namespace WC.Data.Query.Entities
{
    public partial class DocumentSection
    {
        public DocumentSection()
        {
            Comments = new HashSet<Comment>();
            DocumentSubsections = new HashSet<DocumentSubsection>();
            Documents = new HashSet<Document>();
            GuidanceContents = new HashSet<GuidanceContent>();
            JobSectionMappings = new HashSet<JobSectionMapping>();
            SignOffs = new HashSet<SignOff>();
        }

        public int SectionId { get; set; }
        public string SectionName { get; set; } = null!;
        public bool IsActive { get; set; }


        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<DocumentSubsection> DocumentSubsections { get; set; }
        public virtual ICollection<Document> Documents { get; set; }
        public virtual ICollection<GuidanceContent> GuidanceContents { get; set; }
        public virtual ICollection<JobSectionMapping> JobSectionMappings { get; set; }
        public virtual ICollection<SignOff> SignOffs { get; set; }
        public virtual ICollection<DeliverableInterimSectionSignOff> DeliverableInterimSectionSignOffs { get; set; }

    }
}
