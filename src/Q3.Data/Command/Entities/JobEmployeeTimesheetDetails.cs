

namespace WC.Data.Command.Entities
{
    public class JobEmployeeTimesheetDetails
    {
        public int JobEmployeeTimesheetDetailsId { get; set; }
        public int JobId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public decimal ActualHours { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Job Job { get; set; }
        public User User { get; set; }
    }
}
