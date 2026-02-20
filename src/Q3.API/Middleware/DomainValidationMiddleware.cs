using WC.Shared.CommonHelper;
using WC.Shared.Config;

namespace WC.API.Middleware
{
    public class DomainValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string[] _allowedDomains;
        private readonly bool _domainValidationEnabled;

        public DomainValidationMiddleware(RequestDelegate next, ConfigurationOptions configuration)
        {
            _next = next;

            _allowedDomains = configuration.DomainConfigurations.AllowedDomains.Split(',') ?? Array.Empty<string>();

            _domainValidationEnabled = configuration.ToggleSettings.DomainValidationEnabled;
        }

        public async Task Invoke(HttpContext context)
        {
            var origin = context.Request.Headers[AppConstants.ApiHeaders.Origin].FirstOrDefault() ?? context.Request.Headers[AppConstants.ApiHeaders.Referer].FirstOrDefault();
            string errorMessage = "Access Denied: You are not authorized to access this resource.";

            if (_domainValidationEnabled)
            {
                if (string.IsNullOrWhiteSpace(origin))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync(errorMessage);
                    return;
                }

                try
                {
                    var uri = new Uri(origin);
                    string host = uri.Host;

                    if (!_allowedDomains.Contains(host, StringComparer.OrdinalIgnoreCase))
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;

                        await context.Response.WriteAsync(errorMessage);

                        return;
                    }
                }
                catch (UriFormatException)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;

                    await context.Response.WriteAsync(errorMessage);

                    return;
                }
            }

            await _next(context);
        }
    }
}
