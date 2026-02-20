namespace WC.Data.Query.Dto.Job
{
    public class GetJobCodeDto
    {
        public int JobId { get; set; }
        public string? JobCode { get; set; }
        public string? JobName { get; set; }
        public bool IsHistorical { get; set; }
    }
}
