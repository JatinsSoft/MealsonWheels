namespace WC.Shared.DTO.Team
{
    public class ChangeTeamMemberStatusRequestDto
    {
        public int JobMemberId { get; set; }
        public bool  IsActive { get; set; }
    }
}
