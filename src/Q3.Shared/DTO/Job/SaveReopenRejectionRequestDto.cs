namespace WC.Shared.DTO.Job
{
    public class SaveReopenRejectionRequestDto
    {
        public int JobId { get; set; }
        public string RejectionReason { get; set; } = null!;
    }
}
