
namespace WC.Shared.DTO.Job
{
    public class ReopenRequestCreateDto
    {
        public int JobId { get; set; }
        public string ReopenReason { get; set; } = string.Empty;
    }
}
