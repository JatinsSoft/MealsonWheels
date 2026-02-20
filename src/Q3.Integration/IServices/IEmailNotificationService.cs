
using WC.Integration.DTO;

namespace WC.Integration.IServices
{
    public interface IEmailNotificationService
    {
        Task<(bool success, string message)> SendJobEmailAsync(List<Recipient> toEmail, string subject, string htmlTemplatePath, object? placeholdersData = null);
        Task<(bool success, string message)> SendJobEmailWithBodyAsync(List<Recipient> toEmail, string subject, string body);
        Task<(bool success, string message)> SendJobEmailWithCcAsync(List<Recipient> toEmail, List<Recipient>? ccEmail,string subject, string htmlTemplatePath, object? placeholdersData = null);
    }
}
