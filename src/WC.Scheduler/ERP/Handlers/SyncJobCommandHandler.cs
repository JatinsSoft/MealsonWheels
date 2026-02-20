using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using WC.Data.Command.Dto.Job;
using WC.Data.Command.IRepository.ERP;
using WC.Integration.Command.Email;
using WC.Integration.DTO;
using WC.Integration.ERP.Models.Response;
using WC.Integration.IServices;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Scheduler.Orchestrator;
using WC.Shared.Config;

namespace WC.Scheduler.ERP.Handlers
{
    public class SyncJobCommandHandler : IRequestHandler<SyncJobCommand, JobResponse>
    {
       
        private readonly IErpJobService _erpJobService;
        private readonly IJobSyncRepository _jobSyncRepository;
        private readonly ILogger<SyncJobCommandHandler> _logger;
        
        private readonly IMapper _mapper;
        private readonly SharePointJobService _sharePointJobService;
        private readonly string _frontEndUrl;
        private readonly IEmailNotificationService _emailService;
        private readonly ConfigurationOptions _settings;

        public SyncJobCommandHandler(IErpJobService jobService, IJobSyncRepository jobSyncRepository, SharePointJobService sharePointJobService, IMapper mapper, ILogger<SyncJobCommandHandler> logger, ConfigurationOptions settings, IEmailNotificationService emailService)
        {
            _erpJobService = jobService;
            _jobSyncRepository = jobSyncRepository;
            _sharePointJobService = sharePointJobService;
            _mapper = mapper;
            _logger = logger;
            _emailService = emailService;
            _settings = settings;
            _frontEndUrl = _settings.TenantDetails.AppOnlyFlow.FrontEndUrl;

        }
       
        public async Task<JobResponse> Handle(SyncJobCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Job Sync Started....");

            var erpJobs = await _erpJobService.GetJobsAsync(cancellationToken);

            var jobResponse = new JobResponse
            {
                Success = true,
                Data = erpJobs,
                Message = "Job data fetched successfully."
            };


            _logger.LogInformation("Inserting or updating {Count} Jobs in DB...", erpJobs.Count);

            var jobSyncResult = await _jobSyncRepository.SynchronizeJobAsync(_mapper.Map<List<JobDto>>(erpJobs), _settings.TenantDetails.FolderDetails.DocumentLibraryPath, _settings.TenantDetails.FolderDetails.RealtivePath,_settings.TenantDetails.AppOnlyFlow.SystemUser, cancellationToken);
            
            var syncResponse = new JobResponse
            {
                Success = true,
                Data = _mapper.Map<List<WC.Shared.DTO.Job.Job>>(jobSyncResult.Response.Jobs),
                Message = "Job data synced successfully."
            };
            _logger.LogInformation("Job sync complete.");


            var allQrmg = await _jobSyncRepository.GetQrmgEmails(cancellationToken);

            foreach (var job in jobSyncResult.Response.Jobs)
            {
                var nomalizedJobCode = SharedHelper.NormalizeScope(job.JobCode);
                
                List<Recipient> toEmails = new List<Recipient>();
                
                try
                {
                    if (job.Ep?.Any() == true)
                    {
                        toEmails.AddRange(job.Ep.Select(email => new Recipient
                        {
                            EmailAddress = new EmailAddress { Address = email }
                        }));
                    }

                    _logger.LogInformation("EP Emails: {EpEmails}", string.Join(", ", job.Ep));
                    if (job.El?.Any() == true)
                    {
                        toEmails.AddRange(job.El.Select(email => new Recipient
                        {
                            EmailAddress = new EmailAddress { Address = email }
                        }));
                    }

                    _logger.LogInformation("EL Emails: {EpEmails}", string.Join(", ", job.El));
                    if (job.Eqr?.Any() == true)
                    {
                        toEmails.AddRange(job.Eqr.Select(email => new Recipient
                        {
                            EmailAddress = new EmailAddress { Address = email }
                        }));
                    }

                    _logger.LogInformation("EQR Emails: {EpEmails}", string.Join(", ", job.Eqr));
                    var rnqpillarEmails = await _jobSyncRepository.GetRnQPillarEmailsByBusinessUnit(job.Bu, cancellationToken);

                    await _sharePointJobService.EnsureJobStructureAndPermissionsAsync(_mapper.Map<WC.Shared.DTO.Job.Job>(job), allQrmg, rnqpillarEmails);

                    _logger.LogInformation("Updating SharePoint Status for Job {jobId}", job.ErpJobId);
                    await _jobSyncRepository.UpdateSharePointStatusForJob(job.ErpJobId, cancellationToken);

                    var assignmentId = await _jobSyncRepository.GetJobAssignmentIdByJob(job.ErpJobId, cancellationToken);
                    var dmsNumber = await _jobSyncRepository.GetDmsNumber(job.ErpJobId, cancellationToken);

                    if (toEmails.Any())
                    {
                        var dmsLink = $"{_frontEndUrl}";
                        var emailResponse = await SendJobEmailAsync(toEmails, job.JobCode, job.JobName, job.ClientName, SharedHelper.NormalizeScope(job.Bu), assignmentId, dmsLink, dmsNumber);

                        if (!emailResponse.success)
                        {
                            _logger.LogError(emailResponse.message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process job {job}", nomalizedJobCode);
                }
            }

            if (syncResponse.Success)
            {
                return syncResponse;
            }
            return new JobResponse();
        }

        public async Task<(bool success, string message)> SendJobEmailAsync(List<Recipient> toEmail, string jobCode, string jobName, string clientName, string bu, string assignmentId, string dmsLink, string dmsNumber)
        {

            var body = $@"Dear User,<br/><br/>This is to inform you that the {dmsNumber} for {clientName} – {jobCode} has been created successfully and can be accessed using the link <a href=""{dmsLink}"">{dmsLink}</a><br/><br/>Note : This is a system generated email. Please do not reply.";
            try
            {
                await _emailService.SendJobEmailWithBodyAsync(toEmail, $"New Job Assigned: {jobName}", body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error Occured While sending Email for JobName - {jobCode}");
            }

            return (true, string.Empty);
        }
    }

}
