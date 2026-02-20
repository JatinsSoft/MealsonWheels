using Refit;

namespace WC.Integration.Command.Email
{
    public interface IGraphApi
    {
        [Post("/v1.0/users/{userEmail}/sendMail")]
        Task<HttpResponseMessage> SendMailAsync(string userEmail,[Body] object emailPayload);
    }
}
