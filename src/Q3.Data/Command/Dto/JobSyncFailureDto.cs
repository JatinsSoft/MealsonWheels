
namespace WC.Data.Command.Dto
{
    public class JobSyncFailureDto
    {
        public int TotalJobsScanned { get; set; }
        public int JobsSuccededCount { get; set; }
        public int TotalJobsFailedCount { get; set; }
        public List<JobSyncFailureDetailDto> FailedJobsDetails { get; set; }
        public List<JobSyncSuccessDetailDto> SuccessJobsDetails { get; set; }
        public List<string> ActionDmsNumbers { get; set; }
        public List<EmployeeSyncFailureDto> EmployeeFailureDetails { get; set; }
        public List<ApiExecutionSummary> ApiExecutionSummary { get; set; }
    }

    public class JobSyncFailureDetailDto
    {
        public string JobId { get; set; }
        public string JobCode { get; set; }
        public string Reason { get; set; }
        public DateTime? CreatedAt { get; set; } 
    }

    public class JobSyncSuccessDetailDto
    {
        public string JobId { get; set; }
        public string DmsNumber { get; set; }
    }

    public class EmployeeSyncFailureDto
    {
        public string EmployeeId { get; set; }
        public string FailureReason { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
    public class ApiExecutionSummary
    {
        public string JobName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Status { get; set; }
    }
}
