namespace WC.Shared.DTO
{
    public class UserContext
    {
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Bearer { get; set; } = string.Empty;
    }
}
