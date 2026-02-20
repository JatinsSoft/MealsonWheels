
using Newtonsoft.Json;

namespace WC.Integration.ERP.Models.Request
{
    public class JobTimeSheetRequest
    {
        [JsonProperty("jobIDs")]
        public List<string> JobIDs { get; set; }
    }
}
