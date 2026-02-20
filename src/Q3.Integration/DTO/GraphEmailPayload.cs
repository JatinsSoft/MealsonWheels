using Newtonsoft.Json;

namespace WC.Integration.DTO
{
    public class GraphEmailPayload
    {
        public Message Message { get; set; }
        public bool SaveToSentItems { get; set; } = false;
    }

    public class Message
    {
        public string Subject { get; set; }
        public Body Body { get; set; }
        public List<Recipient> ToRecipients { get; set; }
        [JsonProperty("ccRecipients", NullValueHandling = NullValueHandling.Ignore)]
        public List<Recipient> CcRecipients { get; set; }
    }

    public class Body
    {
        public string ContentType { get; set; } = "HTML";
        public string Content { get; set; }
    }

    public class Recipient
    {
        public EmailAddress EmailAddress { get; set; }
    }

    public class EmailAddress
    {
        public string Address { get; set; }
    }
}
