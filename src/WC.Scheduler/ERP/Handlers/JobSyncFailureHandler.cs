using MediatR;
using Microsoft.Extensions.Logging;
using System.Text;
using WC.Data.Command.IRepository.ERP;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Shared.Config;

namespace WC.Scheduler.ERP.Handlers
{
    public class JobSyncFailureHandler : IRequestHandler<JobSyncFailureCommand, bool>
    {
        private readonly IJobSyncFailureNotificationRepository _jobSyncFailureNotificationRepository;
        private readonly ILogger<JobSyncFailureHandler> _logger;
        private readonly ConfigurationOptions _settings;
        private readonly IEmailNotificationService _emailService;
        private readonly string _templateBasePath;

        public JobSyncFailureHandler(IJobSyncFailureNotificationRepository jobSyncFailureNotificationRepository, ILogger<JobSyncFailureHandler> logger, ConfigurationOptions settings, IEmailNotificationService emailService)
        {
            _jobSyncFailureNotificationRepository = jobSyncFailureNotificationRepository;
            _logger = logger;
            _settings = settings;
            _emailService = emailService;
            _templateBasePath = Path.Combine(Directory.GetCurrentDirectory(),settings.TenantDetails.FolderDetails.EmailTemplatesPath);
        }

        public async Task<bool> Handle(JobSyncFailureCommand request, CancellationToken cancellationToken)
        {
            var jobSyncFailureNotifications = await _jobSyncFailureNotificationRepository.JobSyncFailureNotification(_settings.ERP.ActionDmsDays, cancellationToken);
            
            StringBuilder failureDetails = new StringBuilder();
            if (jobSyncFailureNotifications.FailedJobsDetails == null || !jobSyncFailureNotifications.FailedJobsDetails.Any())
            {
                failureDetails.AppendLine($"<tr style = \"background-color:#f8d7da;\">" +
                    $"<td style = \"padding:8px 12px;\" colspan=\"4\">No DMS record failures were reported</td>" +
                    $"</tr>");
            }
            else
            {
                foreach (var failedJobs in jobSyncFailureNotifications.FailedJobsDetails)
                {
                    failureDetails.AppendLine($"<tr style = \"background-color:#f8d7da;\">" +
                        $"<td style = \"padding:8px 12px;\">{failedJobs.JobId}</td>" +
                        $"<td style = \"padding:8px 12px;\">{failedJobs.JobCode}</td>" +
                        $"<td style = \"padding:8px 12px;\">{failedJobs.Reason}</td>" +
                        $"<td style = \"padding:8px 12px;\">{failedJobs.CreatedAt}</td>" +
                        $"</tr>");
                }
            }

            StringBuilder successDetails = new StringBuilder();
            if (jobSyncFailureNotifications.SuccessJobsDetails == null || !jobSyncFailureNotifications.SuccessJobsDetails.Any())
            {
                successDetails.AppendLine($"<tr style = \"background-color:#cef0d0;\">" +
                    $"<td style = \"padding:8px 12px;\" colspan=\"2\">No jobs were successfully synced</td>" +
                    $"</tr>");
            }
            else
            {
                foreach (var successJobs in jobSyncFailureNotifications.SuccessJobsDetails)
                {

                    successDetails.AppendLine($"<tr style = \"background-color:#cef0d0;\">" +
                        $"<td style = \"padding:8px 12px;\">{successJobs.JobId}</td>" +
                        $"<td style = \"padding:8px 12px;\">{successJobs.DmsNumber}</td>" +
                        $"</tr>");
                }
            }

            StringBuilder dmsNumberAudit = new StringBuilder();
            if (jobSyncFailureNotifications.ActionDmsNumbers == null || !jobSyncFailureNotifications.ActionDmsNumbers.Any())
            {
                dmsNumberAudit.AppendLine($"<tr style = \"background-color:#cef0d0;\">" +
                    $"<td style = \"padding:8px 12px;\" >No actions were performed on DMS records</td>" +
                    $"</tr>");
            }
            else
            {
                foreach (var audit in jobSyncFailureNotifications.ActionDmsNumbers)
                {

                    dmsNumberAudit.AppendLine($"<tr style = \"background-color:#cef0d0;\">" +
                        $"<td style = \"padding:8px 12px;\">{audit}</td>" +
                        $"</tr>");
                }
            }

            StringBuilder employeeFailure = new StringBuilder();
            if (jobSyncFailureNotifications.EmployeeFailureDetails == null || !jobSyncFailureNotifications.EmployeeFailureDetails.Any())
            {
                employeeFailure.AppendLine($"<tr style = \"background-color:#f8d7da;\">" +
                    $"<td style = \"padding:8px 12px;\" colspan=\"3\">No employee record synchronization failures occurred</td>" +
                    $"</tr>");
            }
            else
            {
                foreach (var emplfail in jobSyncFailureNotifications.EmployeeFailureDetails)
                {

                    employeeFailure.AppendLine($"<tr style = \"background-color:#f8d7da\">" +
                        $"<td style = \"padding:8px 12px;\">{emplfail.EmployeeId}</td>" +
                        $"<td style = \"padding:8px 12px;\">{emplfail.FailureReason}</td>" +
                        $"<td style = \"padding:8px 12px;\">{emplfail.TimeStamp}</td>" +
                        $"</tr>");
                }
            }

            StringBuilder apiExecutionSummary = new StringBuilder();
            if (jobSyncFailureNotifications.ApiExecutionSummary == null || !jobSyncFailureNotifications.ApiExecutionSummary.Any())
            {
                apiExecutionSummary.AppendLine($"<tr style = \"background-color:#cef0d0;\">" +
                    $"<td style = \"padding:8px 12px;\" colspan=\"4\">No API executions recorded.</td>" +
                    $"</tr>");
            }
            else
            {
                foreach (var apiSummary in jobSyncFailureNotifications.ApiExecutionSummary)
                {

                    apiExecutionSummary.AppendLine($"<tr style = \"background-color:#cef0d0;\">" +
                        $"<td style = \"padding:8px 12px;\">{apiSummary.JobName}</td>" +
                        $"<td style = \"padding:8px 12px;\">{apiSummary.StartTime}</td>" +
                        $"<td style = \"padding:8px 12px;\">{apiSummary.EndTime}</td>" +
                        $"<td style = \"padding:8px 12px;\">{apiSummary.Status}</td>" +
                        $"</tr>");
                }
            }
            var placeholders = new
            {
                TotalJobsScanned = jobSyncFailureNotifications.TotalJobsScanned,
                SuccessJobsCount = jobSyncFailureNotifications.JobsSuccededCount,
                FailureJobsCount = jobSyncFailureNotifications.TotalJobsFailedCount,
                FailureRows = failureDetails.ToString(),
                SuccessRows = successDetails.ToString(),
                ActionDms = dmsNumberAudit.ToString(),
                EmployeeFailureRows = employeeFailure.ToString(),
                ExecutionSummaryRows = apiExecutionSummary.ToString()
            };
        
            List<Recipient> recipients = _settings.TenantDetails.AppOnlyFlow.SkippedJobsEmailList?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                   .Select(email => email.Trim())
                    .Where(email => !string.IsNullOrWhiteSpace(email))
                    .Select(email => new Recipient
                    {
                        EmailAddress = new EmailAddress { Address = email }
                    })
                    .ToList();

            List<Recipient> dmsBusinessRecipients = _settings.TenantDetails.AppOnlyFlow.DmsBusinessEmailList?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                   .Select(email => email.Trim())
                    .Where(email => !string.IsNullOrWhiteSpace(email))
                    .Select(email => new Recipient
                    {
                        EmailAddress = new EmailAddress { Address = email }
                    })
                    .ToList();

            var failureTemplatePath = Path.Combine(_templateBasePath, "JobSyncFailedNotification.html");
            var successTemplatePath = Path.Combine(_templateBasePath, "JobSyncSuccessNotification.html");

            
            // Send email
            try
            {
                var failureSubject = $"Daily ERP–DMS Synchronization Status Summary";
               var summemail =  await _emailService.SendJobEmailAsync(
                       recipients,
                       failureSubject,
                       failureTemplatePath,
                       placeholders
                   );

                var successSubject = $"DMS Records – Successful Creations & Actions Taken";
                var summemailCc = await _emailService.SendJobEmailWithCcAsync(
                       dmsBusinessRecipients,
                       recipients,
                       successSubject,
                       successTemplatePath,
                       placeholders
                   );
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending job sync failure/success notification email.");
                return false;
            }


        }
    }
}
