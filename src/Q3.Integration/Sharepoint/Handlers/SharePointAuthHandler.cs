using System.Net.Http.Headers;

using WC.Security.TokenProvider.ITokenServices;

namespace WC.Integration.Sharepoint.Handlers
{
    public class SharePointAuthHandler : DelegatingHandler
    {
        private readonly ITokenProvider _tokenProvider;
        private readonly Func<Task<(string accessToken, string upn)>>? _userAccessTokenProvider;
        private readonly bool _useOnBehalfOf;
        private readonly string _scope;

        public SharePointAuthHandler(
            ITokenProvider tokenProvider,
            Func<Task<(string accessToken, string upn)>>? userAccessTokenProvider = null,
            bool useOnBehalfOf = false,
            string scope = null)
        {
            _tokenProvider = tokenProvider ?? throw new ArgumentNullException(nameof(tokenProvider));
            _userAccessTokenProvider = userAccessTokenProvider;
            _useOnBehalfOf = useOnBehalfOf;
            _scope = scope;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            string token;

            if (_useOnBehalfOf && _userAccessTokenProvider != null)
            {
                var userAccessToken = await _userAccessTokenProvider.Invoke();

                if (string.IsNullOrEmpty(userAccessToken.accessToken))
                {
                    throw new InvalidOperationException("User access token not available for OBO flow.");
                }

                token = await _tokenProvider.GetOnBehalfOfTokenUsingCertificateAsync(userAccessToken.accessToken , userAccessToken.upn);
            }
            else
            {
                token = await _tokenProvider.GetAppOnlyAuthTokenUsingCertificateAsync(_scope);
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
