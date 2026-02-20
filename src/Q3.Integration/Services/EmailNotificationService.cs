using WC.Integration.Command.Email;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Shared.Config;
using System.Reflection;

namespace WC.Integration.Services
{
    public class EmailNotificationService : IEmailNotificationService
    {
        private readonly IGraphApi _graphApi;
        private readonly string _fromEmail; 

        public EmailNotificationService(IGraphApi graphApi, ConfigurationOptions configurationOptions)
        {
            _graphApi = graphApi;
            _fromEmail = configurationOptions.TenantDetails.AppOnlyFlow.FromEmail;
        }

        /// <summary>
        /// Sends email using Microsoft Graph API, replacing placeholders if placeholdersData is provided
        /// </summary>
        public async Task<(bool success, string message)> SendJobEmailAsync(
            List<Recipient> toEmail,
            string subject,
            string htmlTemplatePath,
            object? placeholdersData = null
            )
        {
            if (!File.Exists(htmlTemplatePath))
                return (false, $"Template file not found: {htmlTemplatePath}");

            // Read HTML template from file
            var bodyContent = await File.ReadAllTextAsync(htmlTemplatePath);

            if (placeholdersData != null)
            {
                bodyContent = ReplacePlaceholdersRecursive(bodyContent, placeholdersData);
            }

            var payload = new GraphEmailPayload
            {
                Message = new Message
                {
                    Subject = subject,
                    Body = new Body
                    {
                        Content = bodyContent
                    },
                    ToRecipients = toEmail,
                    CcRecipients = null
                }
            };

            var response = await _graphApi.SendMailAsync(_fromEmail, payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, $"Graph email failed: {error}");
            }

            return (true, string.Empty);
        }

        public async Task<(bool success, string message)> SendJobEmailWithCcAsync(List<Recipient> toEmail,
            List<Recipient>? ccEmail,string subject,string htmlTemplatePath,object? placeholdersData = null)
        {
            if (!File.Exists(htmlTemplatePath))
                return (false, $"Template file not found: {htmlTemplatePath}");

            // Read HTML template from file
            var bodyContent = await File.ReadAllTextAsync(htmlTemplatePath);

            if (placeholdersData != null)
            {
                bodyContent = ReplacePlaceholdersRecursive(bodyContent, placeholdersData);
            }

            var payload = new GraphEmailPayload
            {
                Message = new Message
                {
                    Subject = subject,
                    Body = new Body
                    {
                        Content = bodyContent
                    },
                    ToRecipients = toEmail,
                    CcRecipients = ccEmail?.Any() == true ? ccEmail : null
                }
            };

            var response = await _graphApi.SendMailAsync(_fromEmail, payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, $"Graph email failed: {error}");
            }

            return (true, string.Empty);
        }

        public async Task<(bool success, string message)> SendJobEmailWithBodyAsync(List<Recipient> toEmail,string subject,string body)
        {
            var payload = new GraphEmailPayload
            {
                Message = new Message
                {
                    Subject = subject,
                    Body = new Body
                    {
                        ContentType = "HTML",
                        Content = body
                    },
                    ToRecipients = toEmail
                }
            };

            var response = await _graphApi.SendMailAsync(_fromEmail, payload);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return (false, $"Graph email failed: {error}");
            }

            return (true, "Success");
        }

        private static string ReplacePlaceholdersRecursive(string htmlTemplate, object? data, string prefix = "")
        {
            if (data == null)
                return htmlTemplate;

            var properties = data.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                if (property.GetIndexParameters().Length > 0)
                    continue;

                var value = property.GetValue(data);
                string propertyName = property.Name;

                string placeholder = string.IsNullOrEmpty(prefix)
                    ? $"@@{propertyName}"
                    : $"@@{prefix}.{propertyName}";

                if (IsSimpleType(property.PropertyType))
                {
                    htmlTemplate = htmlTemplate.Replace(placeholder, value?.ToString() ?? string.Empty);
                }
                else
                {
                    htmlTemplate = ReplacePlaceholdersRecursive(
                        htmlTemplate,
                        value,
                        string.IsNullOrEmpty(prefix) ? propertyName : prefix + "." + propertyName
                    );
                }
            }

            return htmlTemplate;
        }

        private static bool IsSimpleType(Type type)
        {
            return type.IsPrimitive
                || type.IsEnum
                || type.Equals(typeof(string))
                || type.Equals(typeof(decimal))
                || type.Equals(typeof(DateTime))
                || type.Equals(typeof(DateTimeOffset))
                || type.Equals(typeof(Guid));
        }
    }
}
