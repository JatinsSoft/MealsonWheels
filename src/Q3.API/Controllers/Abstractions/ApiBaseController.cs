using Microsoft.AspNetCore.Mvc;

using WC.API.ApiUtils;
using WC.Shared.Config;
using WC.Shared.DTO;

namespace WC.API.Controllers.Abstractions
{
    [ApiController]
    public class ApiBaseController<T> : ControllerBase
    {
        protected ILogger _logger { get; }
        protected readonly ConfigurationOptions _configurationOptions = null;

        public ApiBaseController(ILogger<T> logger, ConfigurationOptions configurationOptions)
        {
            _logger = logger;
            _configurationOptions = configurationOptions;
        }

        public string ipAddress => ApiHelper.GetIpAddress(HttpContext);
        

        public UserContext UserContext => ApiHelper.GetUserContext(HttpContext, _configurationOptions.ToggleSettings.CookieEnabled);
        public RoleContext RoleContext => ApiHelper.GetRoleContext(HttpContext);

        public string AccessToken => ApiHelper.GetAccessToken(HttpContext, _configurationOptions.ToggleSettings.CookieEnabled);

    }
}
