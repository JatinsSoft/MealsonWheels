namespace WC.Shared.DTO.Admin
{
    public class GuidanceContentDto
    {
        public int GuidanceID { get; set; }
        public int BusinessUnitID { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public int SectionID { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
