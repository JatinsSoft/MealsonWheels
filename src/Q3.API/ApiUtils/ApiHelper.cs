using Microsoft.AspNetCore.Mvc.Controllers;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

using WC.Shared.CommonHelper;
using WC.Shared.DTO;

using static WC.Shared.CommonHelper.AppConstants;
using static WC.Shared.Enums.Enum;

namespace WC.API.ApiUtils
{
    public static class ApiHelper
    {
        internal static TheaderType? GetHeaderValue<TheaderType>(string headerKey, HttpContext httpContext) where TheaderType : class
        {
            if (!string.IsNullOrEmpty(httpContext.Request.Headers[headerKey]))
            {
                string? headerValue = httpContext.Request.Headers[headerKey];

                if(string.IsNullOrEmpty(headerValue))
                {
                    return default;
                }
                TheaderType? convertedValue = headerValue.Convert<TheaderType>();
                
                if (convertedValue != null)
                {
                    return convertedValue;
                }
            }

            return default;
        }

        internal static string GetAuthorizationToken(HttpContext context)
        {
            return context.Request.Headers[AppConstants.ApiHeaders.Authorization].ToString();
        }

        internal static JwtSecurityToken ReadJwtToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();

            return (JwtSecurityToken)handler.ReadToken(token);
        }

        internal static string ConstructHttpResponse(int statusCode, string message, string? additionalInformation = $"")
        {
            return JsonSerializer.Serialize(new ErrorDetails()
            {
                StatusCode = statusCode,
                Message = message,
                ApiException = additionalInformation,
            });
        }

        internal static string GetIpAddress(HttpContext httpContext)
        {
            return httpContext.Request.Headers["X-Forwarded-For"].ToString() ?? string.Empty;
        }

        internal static (string controllerName, string actionMethod) GetApiEndPointInformation(HttpContext context)
        {
            var controllerActionDescriptor = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();

            if (controllerActionDescriptor != null)
            {
                return (controllerActionDescriptor.ControllerName, controllerActionDescriptor.ActionName);
            }

            return (string.Empty, string.Empty);
        }

        internal static UserContext GetUserContext(HttpContext httpContext, bool isCookieEnabled)
        {
            string zippedUserContext = string.Empty;
            if (isCookieEnabled)
            {
                zippedUserContext = GetCookie(httpContext) ?? string.Empty;
            }
            else
            {
                zippedUserContext = GetHeaderValue<string>(ApiHeaders.UserContext, httpContext) ?? string.Empty;
            }
            

            if (!string.IsNullOrEmpty(zippedUserContext))
            {
                var unZippedUserContext = MethodHelper.FromJsonStringToObject<UserContext>(MethodHelper.Unzip(zippedUserContext));

                if (unZippedUserContext != null)
                {
                    return unZippedUserContext;
                }
            }

            return new UserContext();
        }

        internal static RoleContext GetRoleContext(HttpContext httpContext)
        {
            string zippedRoleContext = GetHeaderValue<string>(ApiHeaders.CurrentRoleContext, httpContext) ?? string.Empty;

            if (!string.IsNullOrEmpty(zippedRoleContext))
            {
                var unZippedRoleContext = MethodHelper.FromJsonStringToObject<RoleContext>(MethodHelper.Unzip(zippedRoleContext));

                if (unZippedRoleContext != null)
                {
                    return unZippedRoleContext;
                }
            }

            return new RoleContext();
        }

        internal static string? GetCookie(HttpContext httpContext)
        {
            httpContext.Request.Cookies.TryGetValue(AppConstants.ApiHeaders.CookieToken, out var cookie);

            if (string.IsNullOrEmpty(cookie))
            {
                return string.Empty;
            }

            return cookie;
        }

        internal static string GetEmailFromClaims(string accessToken)
        {
            if (!string.IsNullOrEmpty(accessToken))
            {
                JwtSecurityToken jsonToken = ReadJwtToken(accessToken);

                if (jsonToken != null && jsonToken.Claims != null && jsonToken.Claims.Any())
                {
                    string? upnEmail = GetClaimValue(jsonToken.Claims, AuthorizationKey.Upn.GetDescription());
                    string? uniqueName = GetClaimValue(jsonToken.Claims, AuthorizationKey.UniqueName.GetDescription());

                    return upnEmail ?? uniqueName ?? string.Empty;
                }
            }

            return string.Empty;
        }

        internal static string? GetClaimValue(IEnumerable<Claim> claims, string claimType)
        {
            if (claims != null && claims.Any() && claims.FirstOrDefault(c => c.Type == claimType) != null)
            {
                return claims.FirstOrDefault(c => c.Type == claimType)?.Value;
            }

            return null;
        }

        internal static string? GetAccessToken(HttpContext httpContext, bool isCookieEnabled)
        {
            var userContext = GetUserContext(httpContext, isCookieEnabled);

            return !string.IsNullOrWhiteSpace(userContext.Bearer) ? userContext.Bearer.Substring(JwtClaims.Bearer.GetDescription().Length) : string.Empty;

        }
    }

    internal class ErrorDetails
    {
        public int? StatusCode { get; set; }
        public string? Message { get; set; }
        public string? ApiException { get; set; }
    }
}
