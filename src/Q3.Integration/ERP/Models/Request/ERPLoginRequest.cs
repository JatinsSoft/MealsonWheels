namespace WC.Integration.ERP.Models.Request
{
    public record ERPLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
