namespace WC.API.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class RoleAuthAttribute : Attribute
    {
        public string[] Roles { get; }

        public RoleAuthAttribute(params string[] roles)
        {
            Roles = roles;
        }
    }
}
