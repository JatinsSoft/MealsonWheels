using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System.Security.Cryptography.X509Certificates;
using WC.Shared.Config;
using static WC.Shared.CommonHelper.AppConstants;

namespace WC.Security.TokenProvider.ITokenServices
{
    public class SharePointOnlineTokenProvider : ITokenProvider
    {
        private readonly ConfigurationOptions _configurationOptions;
        private readonly IMemoryCache _cache;
        private readonly ILogger<SharePointOnlineTokenProvider> _logger;

        public SharePointOnlineTokenProvider(ConfigurationOptions configurationOptions, IMemoryCache cache, ILogger<SharePointOnlineTokenProvider> logger)
        {
            _configurationOptions = configurationOptions;
            _cache = cache;
            _logger = logger;

        }

        public async Task<string> GetAppOnlyAuthTokenUsingCertificateAsync(string scope)
        {
            var appFlow = _configurationOptions.TenantDetails.AppOnlyFlow;
            var cacheKey = $"{SharePointConstants.AppFlowCacheKey}-{NormalizeScope(scope)}";

            return await GetTokenInternalAsync(
                clientId: appFlow.AppClientId,
                tenantId: _configurationOptions.TenantDetails.TenantId,
                certPath: appFlow.X509CertificatePath,
                certPassword: appFlow.X509CertificatePassword,
                scope: scope,
                cacheKey: cacheKey,
                onBehalfOfToken: null
            );
        }

        public async Task<string> GetOnBehalfOfTokenUsingCertificateAsync(string userAccessToken, string email)
        {
            var obeFlow = _configurationOptions.TenantDetails.ObeFlow;
            return await GetTokenInternalAsync(
                clientId: obeFlow.AppClientId,
                tenantId: _configurationOptions.TenantDetails.TenantId,
                certPath: obeFlow.X509CertificatePath,
                certPassword: obeFlow.X509CertificatePassword,
                scope: obeFlow.Scope,
                cacheKey: $"{email}-{SharePointConstants.ObeFlowCacheKey}",
                onBehalfOfToken: userAccessToken
            );
        }

        private async Task<string> GetTokenInternalAsync(
            string clientId,
            string tenantId,
            string certPath,
            string certPassword,
            string scope,
            string cacheKey,
            string? onBehalfOfToken)
        {
            _logger.LogInformation("GetTokenInternalAsync Started...");

            if (_cache.TryGetValue(cacheKey, out string cachedToken))
            {
                if (!string.IsNullOrEmpty(cachedToken))
                {
                    return cachedToken;
                }
            }

            if (string.IsNullOrEmpty(certPath) || string.IsNullOrEmpty(certPassword))
            {
                _logger.LogError("Certificate path or password not provided.");
                throw new FileNotFoundException("Certificate path or password not provided.");
            }

            var fullPath = Path.IsPathRooted(certPath)? certPath : Path.Combine(Directory.GetCurrentDirectory(), certPath);

            if (!File.Exists(fullPath))
            {
                _logger.LogError("Certificate file not found");
                throw new FileNotFoundException($"Certificate file not found: {fullPath}");
            }
            
            var certBytes = await File.ReadAllBytesAsync(fullPath);
            var certificate = new X509Certificate2(certBytes,certPassword,
                X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

            if (certificate == null)
            {
                _logger.LogError("Certificate could not be loaded.");
                throw new FileNotFoundException("Certificate could not be loaded.");
            }

            string expectedThumbprint = string.IsNullOrEmpty(onBehalfOfToken) ?
                _configurationOptions.TenantDetails.AppOnlyFlow.Thumbprint
                : _configurationOptions.TenantDetails.ObeFlow.Thumbprint;


            if (!string.Equals(certificate.Thumbprint, expectedThumbprint, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogError("Certificate thumbprint mismatch");
                throw new InvalidOperationException($"Certificate thumbprint mismatch. Expected: {expectedThumbprint}, Actual: {certificate.Thumbprint}");
            }

            _logger.LogInformation("Creating Confidential Client");
            var client = ConfidentialClientApplicationBuilder.Create(clientId)
                .WithTenantId(tenantId)
                .WithCertificate(certificate)
                .Build();

            var scopes = new[] { scope};
            AuthenticationResult result;
            _logger.LogInformation("Fetching Token using client..");
            try
            {
                if (string.IsNullOrEmpty(onBehalfOfToken))
                {

                    // App-only token
                    result = await client.AcquireTokenForClient(scopes).ExecuteAsync();
                }
                else
                {
                    // On-behalf-of token
                    var userAssertion = new UserAssertion(onBehalfOfToken);
                    result = await client.AcquireTokenOnBehalfOf(scopes, userAssertion).ExecuteAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cannot get Token");
                throw new InvalidOperationException("Cannot get Token");
               
            }
            _cache.Set(cacheKey, result.AccessToken, TimeSpan.FromMinutes(55));

            return result.AccessToken;
        }

        public static string NormalizeScope(string scope)
        {
            if (string.IsNullOrEmpty(scope))
                return "unknown";

            // Replace unsafe characters for caching
            return scope
                .Replace("https://", "")
                .Replace("/", "_")
                .Replace(".", "_")
                .Replace(":", "_")
                .Replace(" ", "_"); 
        }
    }
}
