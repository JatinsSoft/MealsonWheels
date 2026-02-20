
namespace WC.Data.Query.Dto.Job
{
    public class SignOffRecordDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime? SignedAt { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;

    }
}
