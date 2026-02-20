
namespace WC.Integration.ERP.Models.Response
{

    public class TimeSheet
    {
        public string JobId { get; set; }
        public bool Found { get; set; }
        public int ProjectFee { get; set; }
        public decimal BudgetedHours { get; set; }
        public decimal ActualHours { get; set; }
        public bool FinalBillingCompleted { get; set; }
        public bool InterimBillingCompleted { get; set; }
        public List<EmployeeActualHours> EP { get; set; }
        public List<EmployeeActualHours> EQR { get; set; }
        public List<EmployeeActualHours> EL { get; set; }
        public List<EmployeeActualHours> ET { get; set; }
    }

    public class EmployeeActualHours
    {
        public string EmployeeID { get; set; }
        public decimal ActualHours { get; set; }
    }
}
