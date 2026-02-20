using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;

using WC.API.ApiUtils;
using WC.API.Attributes;
using WC.Shared.Config;
using WC.Shared.DTO;

using static WC.Shared.CommonHelper.AppConstants;
using static WC.Shared.Enums.Enum;

namespace WC.API.Middleware
{
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ConfigurationOptions _configuration;

        private readonly string InvalidTokenError = "Invalid token";

        public AuthorizationMiddleware(RequestDelegate next, ConfigurationOptions configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            //check erp api header for api-key
            if (context.Request.Headers.TryGetValue(ApiHeaders.ApiKey, out var apiKey) )
            {
                if (CheckEndpointForApiKeyAuth(context, apiKey))
                {
                    await _next(context);
                    return;
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync(InvalidTokenError);
                    return;
                }
            }

            if (context.Request.Path.HasValue && !context.Request.Path.Value.Contains("hangfire"))
            {
                string token = string.Empty;
                bool isRoleAuthRequired = true;
                var handler = new JwtSecurityTokenHandler();



                //verify token parameters
                if (context.Request.Path.HasValue && !context.Request.Path.Value.Contains("healthcheck"))
                {

                    if (context.Request.Path.HasValue && context.Request.Path.Value.Contains("usersession"))  //get token from auth header
                    {
                        token = ApiHelper.GetAuthorizationToken(context)?.Substring(JwtClaims.Bearer.GetDescription().Length) ?? string.Empty;
                        isRoleAuthRequired = false;
                    }
                    else   // get token from cookie or user context header depending on config
                    {
                        token = ApiUtils.ApiHelper.GetAccessToken(context, _configuration.ToggleSettings.CookieEnabled) ?? string.Empty;

                        if (string.IsNullOrWhiteSpace(token))
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsync(InvalidTokenError);
                            return;
                        }
                    }

                    try
                    {
                        var principal = handler.ValidateToken(token, GetTokenValidationParameters(token), out var validatedToken);
                        context.User = principal;
                    }
                    catch (Exception ex)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsync(InvalidTokenError);
                        return;
                    }

                    // roles authorization
                    if (isRoleAuthRequired)
                    {
                        RoleContext roleContext = ApiHelper.GetRoleContext(context);
                        var endpoint = context.GetEndpoint();
                        var roleAttributes = endpoint?.Metadata?.GetOrderedMetadata<RoleAuthAttribute>();

                        if (roleAttributes != null && roleAttributes.Any())
                        {
                            bool hasRequiredRole = roleAttributes.Any(x => x.Roles.Contains(roleContext.RoleMoniker));

                            if (!hasRequiredRole)
                            {
                                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                                await context.Response.WriteAsync(InvalidTokenError);
                                return;
                            }
                        }
                    }
                }
            }

            await _next(context);
        }

        private bool CheckEndpointForApiKeyAuth(HttpContext context, StringValues apiKey)
        {
            var endpoint = context.GetEndpoint();
            var apiKeyAttributes = endpoint?.Metadata?.GetOrderedMetadata<ApiKeyAuthAttribute>();
            if (apiKeyAttributes != null && apiKeyAttributes.Any())
            {
                return apiKey == _configuration.Security.ApiKey;
            }

            return false;
        }

        private TokenValidationParameters GetTokenValidationParameters(string token)
        {
            return new TokenValidationParameters
            {
                ValidateLifetime = true,
                ValidateIssuerSigningKey = false,
                SignatureValidator = (token, _) => new JwtSecurityToken(token),
                ValidateAudience = false,
                ValidateIssuer = false,
                ClockSkew = TimeSpan.Zero
            };

        }
    }
}
