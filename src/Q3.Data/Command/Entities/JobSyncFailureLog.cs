namespace WC.Data.Command.Entities
{
    public class JobSyncFailureLog
    {
        public int JobSyncFailureLogId { get; set; }
        public string JobId { get; set; }
        public string JobCode { get; set; }
        public string Reason { get; set; }
        public bool? IsJobCommit { get; set; }
        public bool? IsJobMemberCommit { get; set; }
        public bool? IsSharepointSynced { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
