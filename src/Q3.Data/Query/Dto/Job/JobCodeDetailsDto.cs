namespace WC.Data.Query.Dto.Job
{
    public class JobCodeDetailsDto
    {
        public string JobCode { get; set; }
        public string ProjectName { get; set; }
        public int BusinessUnitId { get; set; }
        public string BusinessUnitName { get; set; }
        public string AssessmentId { get; set; }
        public string Solution { get; set; }
        public string ClientName { get; set; }
        public string Status { get; set; }
        public decimal BudgetHrs { get; set; }
        public decimal ActualHours { get; set; }
        public string EngagementPartner { get; set; }
        public string EngagementLeader { get; set; }
        public bool HasEqr { get; set; }
        public bool? IsReopened { get; set; }
    }
}
