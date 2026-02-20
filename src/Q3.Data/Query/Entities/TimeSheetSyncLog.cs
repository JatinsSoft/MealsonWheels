
namespace WC.Data.Query.Entities
{
    public class TimeSheetSyncLog
    {
        public int TimeSheetSyncLogId { get; set; }
        public string JobId { get; set; }
        public string FailureReason { get; set; }
        public string? Exception { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
