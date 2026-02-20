using Newtonsoft.Json;

namespace WC.Integration.ERP.Models.Request
{
    public class JobAccessChangeTrackRequest
    {
        [JsonProperty("t_Days")]
        public int Days { get; set; }
    }
}
