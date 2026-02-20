namespace WC.Shared.DTO.Admin
{
    public class SaveUserWithRoleRequestDto
    {
        public int UserId { get; set; }
        public int? UserRoleId { get; set; }
        public int RoleId { get; set; }
        public int? BusinessUnitId { get; set; }
    }
}
