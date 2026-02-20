using WC.API.ApiUtils;
using WC.Shared.CommonHelper;
using WC.Shared.Config;

namespace WC.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        protected readonly string infoMessage = "API call {state} in WC.Api.Controllers.{controllername}-{methodName} | CorrelationId: {correlationId} |UserEmail:{email}";
        protected readonly string errorMessage = "Error Occured in WC.RequestLogging.Middleware.{exception} |UserEmail:{email}";
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly bool _logEnabled;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger, ConfigurationOptions configurationOptions)
        {
            _next = next;
            _logger = logger;

            _logEnabled = configurationOptions.ToggleSettings.RequestLogEnabled;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            string userEmail = string.Empty;
            string controllerName = string.Empty;
            string actionName = string.Empty;
            string corelationId = string.Empty;

            try
            {
                if (_logEnabled)
                {
                    corelationId = Guid.NewGuid().ToString();

                    (controllerName, actionName) = ApiHelper.GetApiEndPointInformation(httpContext);

                    _logger.LogInformation(infoMessage, "start", controllerName, actionName, corelationId, userEmail);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, errorMessage, MethodHelper.FormatException(ex), userEmail);
            }

            await _next(httpContext);

            if (_logEnabled)
            {
                _logger.LogInformation(infoMessage, "end", controllerName, actionName, corelationId, userEmail);
            }
        }
    }
}
