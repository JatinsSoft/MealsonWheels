
namespace WC.Data.Command.Entities
{
    public class ReOpenDecisionEmail
    {
        public int ReOpenDecisionEmailId { get; set; }
        public required int JobId { get; set; }
        public DateTime Expiry { get; set; }
        public required string EncryptedToken { get; set; }
    }
}
