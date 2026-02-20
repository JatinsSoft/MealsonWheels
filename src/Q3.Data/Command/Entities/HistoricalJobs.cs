namespace WC.Data.Command.Entities
{
    public class HistoricalJob
    {
        public int HistoricalJobId { get; set; }
        public string JobCode { get; set; } = null!;
        public string JobName { get; set; } = null!;
        public string? BusinessUnitId { get; set; }
        public string? ClientName { get; set; }
        public string? Solution { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Erpstatus { get; set; } = null!;
        public string? Offering { get; set; }
        public decimal? BudgetedHours { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EnquiryNumber { get; set; }
        public int? JobFee { get; set; }
        public decimal? ActualHours { get; set; }
        public string? EpId { get; set; }
        public string? EpName { get; set; }
        public decimal? EpActualHours { get; set; }
        public string? ElId { get; set; }
        public string? ElName { get; set; }
        public decimal? ElActualHours { get; set; }
        public string? EqrId { get; set; }
        public string? EqrName { get; set; }
        public decimal? EqrActualHours { get; set; }
        public string? JobId { get; set; }
        public bool IsDmsCreated { get; set; }
        public string? LocationId { get; set; }
        public string? Location { get; set; }
        public string? LocationSub { get; set; }
        public string? ClientId { get; set; }
        public string? Buname { get; set; }
        public string? OfferingId { get; set; }
        public string? OfferingName { get; set; }
        public string? SolutionId { get; set; }
        public decimal? EtActualHours { get; set; }
        public int? TDays { get; set; }
        public decimal? InterimBilling { get; set; }
        public decimal? FinalBilling { get; set; }
    }
}
