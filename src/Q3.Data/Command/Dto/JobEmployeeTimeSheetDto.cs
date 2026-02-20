
namespace WC.Data.Command.Dto
{
    public class JobEmployeeTimeSheetDto
    {
        public string JobId { get; set; }
        public bool Found { get; set; }
        public int ProjectFee { get; set; }
        public decimal BudgetedHours { get; set; }
        public decimal ActualHours { get; set; }
        public decimal FinalBilling { get; set; }
        public decimal InterimBilling { get; set; }
        public List<EmployeeActualHours> EP { get; set; }
        public List<EmployeeActualHours> EQR { get; set; }
        public List<EmployeeActualHours> EL { get; set; }
        public List<EmployeeActualHours> ET { get; set; }
    }

    public record EmployeeActualHours
    {
        public string EmployeeID { get; set; }
        public decimal ActualHours { get; set; }
    }
}
