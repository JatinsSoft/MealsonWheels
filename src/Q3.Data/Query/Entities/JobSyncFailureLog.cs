namespace WC.Data.Query.Entities
{
    public class JobSyncFailureLog
    {
        public int JobSyncFailureLogId { get; set; }
        public string JobId { get; set; }
        public string JobCode { get; set; }
        public string Reason { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
