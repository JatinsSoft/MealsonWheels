using Newtonsoft.Json;

namespace WC.Integration.DTO
{
    public class EnsureUserResponse
    {
        [JsonProperty("d")]
        public D d { get; set; } = new D();

        public class D
        {
            [JsonProperty("Id")]
            public int Id { get; set; }

            [JsonProperty("LoginName")]
            public string LoginName { get; set; } = string.Empty;

            [JsonProperty("Email")]
            public string Email { get; set; } = string.Empty;

            [JsonProperty("Title")]
            public string Title { get; set; } = string.Empty; // optional
        }
    }
}
