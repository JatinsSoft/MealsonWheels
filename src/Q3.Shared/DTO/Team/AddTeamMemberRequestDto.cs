namespace WC.Shared.DTO.Team
{
    public class AddTeamMemberRequestDto
    {
        public int JobId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int BusinessUnitId { get; set; }
        public string? Remark { get; set; }
    }
}

