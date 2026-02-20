namespace WC.Data.Command.Entities
{
    public class JobSyncSuccessLog
    {
        public int JobSyncSuccessLogId { get; set; }
        public string JobId { get; set; }
        public string JobCode { get; set; }
        public bool IsJobCommit { get; set; }
        public bool IsJobMemberCommit { get; set; }
        public bool IsSharepointSynced { get; set; }
        public string DmsNumber { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
