namespace WC.Shared.DTO
{
    public class UserInformation
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserContext { get; set; } = string.Empty;
        public List<RoleInformation> Roles = new List<RoleInformation>();
    }

    public class RoleInformation
    { 
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleMoniker { get; set; } = string.Empty;
        public int? BusinessUnitId { get; set; }
        public string ZippedRoleContext { get; set; } = string.Empty;
    }
}
