namespace WC.Data.Command.Entities
{
    public partial class DocumentSubsection
    {
        public DocumentSubsection()
        {
            Documents = new HashSet<Document>();
        }

        public int SubsectionId { get; set; }
        public int SectionId { get; set; }
        public string RelativeUrlForUpload { get; set; } = null!;
        public string SubsectionName { get; set; } = null!;

        public virtual DocumentSection Section { get; set; } = null!;
        public virtual ICollection<Document> Documents { get; set; }
    }
}
