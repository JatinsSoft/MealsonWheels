namespace WC.Data.Query.Admin
{
    public class GuidanceContentDto
    {
        public int BusinessUnitID { get; set; }
        public string BusinessUnitName { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? Content { get; set; }
    }
}
