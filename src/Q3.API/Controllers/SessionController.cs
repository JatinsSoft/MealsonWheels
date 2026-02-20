using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using WC.API.ApiUtils;
using WC.API.Controllers.Abstractions;
using WC.Business.IBusinessServices;
using WC.Shared.CommonHelper;
using WC.Shared.Config;
using static WC.Shared.Enums.Enum;

namespace WC.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ApiBaseController<SessionController>
    {
        private readonly ISessionService _sessionService;
        public SessionController(ILogger<SessionController> logger, ConfigurationOptions configuration, ISessionService sessionService) : base(logger, configuration)
        {
            _sessionService = sessionService;
        }

        //[ApiKeyAuth]
        [HttpPost("usersession")]
        public async Task<IActionResult> GetUserDetailsFromIdpTokenAndSetSession()
        {
            var token = ApiHelper.GetAuthorizationToken(HttpContext);
            JwtSecurityToken jsonToken = ApiHelper.ReadJwtToken(token.Substring(JwtClaims.Bearer.GetDescription().Length));

            var loginResponse = await _sessionService.FetchUserDetailsFromIdpTokenAndSetSession(jsonToken, token, HttpContext.RequestAborted);

            if (loginResponse != null && loginResponse.Success && loginResponse.Payload != null) 
            {
                SetCookie(AppConstants.ApiHeaders.CookieToken, loginResponse.Payload.UserContext, jsonToken.ValidTo);
                return Ok(loginResponse);
            }

            return new StatusCodeResult(StatusCodes.Status403Forbidden);
        }

        //[JwtAuth]
        [HttpPost("logout")]
        public async Task<IActionResult> RemoveIdpTokenAndSession()
        {
            var response = await _sessionService.RemoveIdpTokenAndSession(UserContext);

            SetCookie(AppConstants.ApiHeaders.CookieToken, "", response.expiryTime.AddMinutes(-5));

            return Ok(response.success);
        }

        private void SetCookie(string cookieName, string cookieValue, DateTime cookieExpirationTime)
        {

            HttpContext.Response.Cookies.Append(cookieName, cookieValue, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = cookieExpirationTime.AddMinutes(-_configurationOptions.DomainConfigurations.ExpiryTimeBufferInMinutes),
                Path = "/",
                Domain = _configurationOptions.DomainConfigurations.CookieDomain
            });
        }
    }
}
