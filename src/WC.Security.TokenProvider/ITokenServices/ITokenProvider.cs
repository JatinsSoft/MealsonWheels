namespace WC.Security.TokenProvider.ITokenServices
{
    public interface ITokenProvider
    {
        public Task<string> GetAppOnlyAuthTokenUsingCertificateAsync(string scope);
        public Task<string> GetOnBehalfOfTokenUsingCertificateAsync(string userAccessToken, string email);
    }
}
