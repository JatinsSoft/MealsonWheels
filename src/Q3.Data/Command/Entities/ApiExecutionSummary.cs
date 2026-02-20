namespace WC.Data.Command.Entities
{
    public class ApiExecutionSummary
    {
        public string JobName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Status { get; set; }
    }
}
