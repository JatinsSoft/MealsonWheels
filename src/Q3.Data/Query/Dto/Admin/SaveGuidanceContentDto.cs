namespace WC.Data.Query.Admin
{
    public class SaveGuidanceContentDto
    {
        public int? GuidanceID { get; set; }   // null for Add, value for Edit
        public int BusinessUnitID { get; set; }
        public int SectionID { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
