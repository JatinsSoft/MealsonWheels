namespace WC.Data.Query.Entities
{
    public class ReOpenDecisionEmail
    {
        public int ReOpenDecisionEmailId { get; set; }
        public required string JobId { get; set; }
        public DateTime Expiry { get; set; }
        public required string EncryptedToken { get; set; }
    }
}
