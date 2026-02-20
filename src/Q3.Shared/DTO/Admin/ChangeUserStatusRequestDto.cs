namespace WC.Shared.DTO.Admin
{
    public class ChangeUserStatusRequestDto
    {
        public int UserId { get; set; }
        public int UserRoleId { get; set; }
        public bool IsActive { get; set; }
    }
}
