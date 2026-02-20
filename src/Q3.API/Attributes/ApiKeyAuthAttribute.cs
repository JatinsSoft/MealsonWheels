namespace WC.API.Attributes
{
    [AttributeUsage(AttributeTargets.Class)] 
    public class ApiKeyAuthAttribute : Attribute
    {
        public ApiKeyAuthAttribute() { }
    }
}
