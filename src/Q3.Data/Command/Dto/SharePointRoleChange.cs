
namespace WC.Data.Command.Dto
{
    public record SharepointRoleChange
    {
        public bool IsCreated { get; set; }
        public string JobId { get; set; }
        public string Bu { get; set; }
        public string Email { get; set; }
        public bool IsNewUser { get; set; }
    }
}
