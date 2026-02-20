
namespace WC.Data.Command.Dto
{
    public class TimeSheetDto
    {
        public int JobEmployeeTimesheetDetailsId { get; set; }
        public int JobId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public decimal ActualHours { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
