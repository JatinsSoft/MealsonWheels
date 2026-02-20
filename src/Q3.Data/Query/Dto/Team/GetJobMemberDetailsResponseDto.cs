namespace WC.Data.Query.Dto.Team
{
    public class GetJobMemberDetailsResponseDto
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int Designation { get; set; }
        public string? Remark { get; set; }
        public string JobCode { get; set; }
    }
}
