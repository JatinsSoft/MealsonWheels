using Microsoft.Extensions.DependencyInjection;

namespace WC.Integration.RefitExtensions
{
    public static class RefitClientBuilderExtensions
    {
        public static IHttpClientBuilder AddStaticHeaders(
           this IHttpClientBuilder builder,
           IDictionary<string, string> headers)
        {
            return builder.ConfigureHttpClient(client =>
            {
                foreach (var header in headers)
                {
                    client.DefaultRequestHeaders.Add(header.Key, header.Value);
                }
            });
        }
    }
}
