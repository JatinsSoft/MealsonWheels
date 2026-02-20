namespace WC.Data.Query.Dto.Admin
{
    public class UserRoleViewDto
    {
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string EmailId { get; set; } = string.Empty;
        public string BusinessUnit { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}
