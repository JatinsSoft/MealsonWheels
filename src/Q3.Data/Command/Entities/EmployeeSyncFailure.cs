
namespace WC.Data.Command.Entities
{
    public class EmployeeSyncFailure
    {
        public int EmployeeSyncFailureId { get; set; }
        public string EmployeeId { get; set; }
        public string FailureReason { get; set; }
        public DateTime? TimeStamp { get; set; }
    }
}
