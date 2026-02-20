namespace WC.Data.Query.Dto.Admin
{
    public class SearchUserRequestDto
    {
        public int RoleId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
