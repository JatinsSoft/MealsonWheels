
namespace WC.Shared.DTO.Team
{
    
    public class EditTeamMemberRequestDto
    {
        public int JobMemberId { get; set; }
        public int? NewRoleId { get; set; }
        public string? Remark { get; set; }
    }

}

