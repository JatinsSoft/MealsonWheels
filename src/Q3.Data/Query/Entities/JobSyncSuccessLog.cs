namespace WC.Data.Query.Entities
{
    public class JobSyncSuccessLog
    {
        public int JobSyncSuccessLogId { get; set; }
        public string JobId { get; set; }
        public string JobCode { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
