namespace WC.Data.Query.Dto.Team
{
    public class JobMemberDto
    {
        public int JobMemberId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
