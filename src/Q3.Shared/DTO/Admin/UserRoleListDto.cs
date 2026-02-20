namespace WC.Shared.DTO.Admin
{
    public class UserRoleListDto
    {
        public string Name { get; set; } = string.Empty;
        public string BusinessUnit { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; } 
        public DateTime? UpdatedAt { get; set; }
        public bool Status { get; set; }
        public int UserRoleId { get; set; }
    }
}
