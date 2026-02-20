namespace WC.Data.Command.Dto.Job
{
    public class JobDto
    {
        public string JobId { get; set; }
        public string? ErpJobId { get; set; }
        public string JobCode { get; set; }
        public string Location { get; set; }
        public string ClientName { get; set; }
        public string JobName { get; set; }
        public string Bu { get; set; }
        public string Offering { get; set; }
        public string Solution { get; set; }
        public List<string> Ep { get; set; }
        public List<string> El { get; set; }
        public List<string> Eqr { get; set; }
        public decimal BudgetedHours { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string JobCodeStatus { get; set; }
        public string EnquiryNumber { get; set; }
        public decimal JobFee { get; set; }
        public decimal ActualHours { get; set; }
    }
}
