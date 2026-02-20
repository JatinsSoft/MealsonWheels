
namespace WC.Shared.DTO.Job
{
    public class ReOpenDecisionEmailDto
    {
        public int JobId { get; set; }
        public DateTime TimeStamp { get; set; }
        public string IntendedUser { get; set; }
        public bool Action { get; set; }
    }
}

