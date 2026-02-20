using System.Text.Json.Serialization;

namespace WC.Shared.Command.Abstractions
{
    public class BaseCommand
    {
        [JsonIgnore]
        public int LoggedInUserId { get; set; }
        [JsonIgnore]
        public string LoggedInUserEmail { get; set; } = string.Empty;
        [JsonIgnore]
        public int CurrentUserRoleId { get; set; }
        [JsonIgnore]
        public string CurrentUserRoleMoniker { get; set; } = string.Empty;
    }
}
