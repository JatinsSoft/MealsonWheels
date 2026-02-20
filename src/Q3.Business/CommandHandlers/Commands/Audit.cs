namespace WC.Business.CommandHandlers.Commands
{
    public class Audit
    {
        public int JobId { get; set; }
        public int ActionTypeId { get; set; }
        public int PerformedByUserId { get; set; }
        public int UserRoleId { get; set; }
        public DateTime ActionTimeStamp { get; set; } = DateTime.Now;
        public string? Remarks { get; set; }
    }


}
