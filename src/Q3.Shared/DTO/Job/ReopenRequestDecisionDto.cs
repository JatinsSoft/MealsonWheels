
namespace WC.Shared.DTO.Job
{
    public class ReopenRequestDecisionDto
    {
        public int JobId { get; set; }
        public bool IsApproved { get; set; }  
        public string? RejectionReason { get; set; }
    }
}
