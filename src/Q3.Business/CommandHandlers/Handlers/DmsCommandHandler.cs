using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Integration.Query.Process;
using WC.Shared.Config;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class DmsCommandHandler : IRequestHandler<CreateDmsCommand, ServiceOperationResult<bool>>
    {
        private readonly IJobCommandRepository _jobCommandRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IEmailNotificationService _emailNotificationService;
        private readonly string _templateBasePath = Path.Combine(AppContext.BaseDirectory, "EmailTemplates");
        private readonly ConfigurationOptions _settings;
        private readonly ILogger<DmsCommandHandler> _logger;
        private readonly IAdminSharepointSync _adminSharepointSync;

        public DmsCommandHandler(IJobCommandRepository jobCommandRepository,IMapper mapper,IMediator mediator, IEmailNotificationService emailNotificationService,  ConfigurationOptions configurationOptions, ILogger<DmsCommandHandler> logger,  IAdminSharepointSync adminSharepointSync)
        {
            _jobCommandRepository = jobCommandRepository;
            _mapper = mapper;
            _mediator = mediator;
            _emailNotificationService = emailNotificationService;
            _templateBasePath = Path.Combine(Directory.GetCurrentDirectory(),configurationOptions.TenantDetails.FolderDetails.EmailTemplatesPath);
            _settings = configurationOptions;
            _logger = logger;
            _adminSharepointSync = adminSharepointSync;
        }

        public async Task<ServiceOperationResult<bool>> Handle(CreateDmsCommand request, CancellationToken cancellationToken)
        {
            if (request.JobId <= 0)
            {
                return ServiceOperationResult.CreateWithFailure<bool>("Invalid JobId supplied.");
            }
          
            var historicalJob = await _jobCommandRepository.GetHistoricalJobByIdAsync(request.JobId, cancellationToken);
            if (historicalJob == null)
            {
                return ServiceOperationResult.CreateWithFailure<bool>("Selected job not found in historical records.");
            }

            var validation = await _jobCommandRepository
                .ValidateDmsCreationAsync(request.JobId, request.LoggedInUserId, cancellationToken);

            if (!validation.IsValid)
            {
                return ServiceOperationResult.CreateWithFailure<bool>(validation.ErrorMessage);
            }
           
            await using var transaction = await _jobCommandRepository.BeginTransactionAsync(cancellationToken);

            try
            {
                
                var jobEntity = _mapper.Map<Job>(historicalJob);
                jobEntity.CreatedAt = DateTime.Now;

                var buId = await _jobCommandRepository.GetBusinessUnitIdByNameAsync(historicalJob.Buname, cancellationToken);

                jobEntity.BusinessUnitId = buId;

               // ERPStatus --> Job.Status 
                jobEntity.Status = historicalJob.Erpstatus?.ToLower() switch
                {
                    "open" => (int)JobStatusEnums.Open,
                    "close" => (int)JobStatusEnums.Archive,
                };

                var newInsertedJob = await _jobCommandRepository
                .InsertJobFromHistoricalAsync(jobEntity, cancellationToken);

            if (!newInsertedJob.IsSuccess)
            {
                    await transaction.RollbackAsync(cancellationToken);
                    return ServiceOperationResult.CreateWithFailure<bool>("Failed to insert job from historical records.");
            }

            var jobMembers = await _jobCommandRepository.GetHistoricalMembersAsync(request.JobId, buId, cancellationToken);
            if (jobMembers == null)
            {
                    await transaction.RollbackAsync(cancellationToken);
                    return ServiceOperationResult.CreateWithFailure<bool>("No job members found in historical records.");
            }

            var insertionResult = await _jobCommandRepository
                .InsertJobMembersAsync(request.JobId, newInsertedJob.Job.JobId, buId, request.LoggedInUserId, cancellationToken);

            if (!insertionResult)
            {
                _logger.LogWarning("Failed to insert job members for JobId: {JobId}", newInsertedJob.Job.JobId);
                await transaction.RollbackAsync(cancellationToken);
                return ServiceOperationResult.CreateWithFailure<bool>("Failed to insert job members from historical records.");
            }

            _logger.LogInformation("Job members inserted successfully for JobId: {JobId}", newInsertedJob.Job.JobId);

            if (newInsertedJob.Job.JobId <= 0)
            {
                _logger.LogWarning("Failed to insert in Job Section Mapping.");
                await transaction.RollbackAsync(cancellationToken);
                return ServiceOperationResult.CreateWithFailure<bool>("Failed to insert in Job Section Mapping.");
            }

            await _jobCommandRepository.DoJobSectionMappingsAsync(
                newInsertedJob.Job.JobId,
                historicalJob.JobId,
                newInsertedJob.BuName,
                _settings.TenantDetails.FolderDetails.RealtivePath,
                cancellationToken);

            var isDmsCreated = await _jobCommandRepository
                .CreateDMSNumberAsync(newInsertedJob.Job.JobId, cancellationToken);

            if (!isDmsCreated)
            {
                    await transaction.RollbackAsync(cancellationToken);
                    return ServiceOperationResult.CreateWithFailure<bool>("Failed to create DMS record.");
            }

            await _jobCommandRepository.MarkHistoricalJobDmsCreatedAsync(request.JobId, cancellationToken);


            await GrantSharePointPermissionsAsync(newInsertedJob, cancellationToken);
            await SendDmsCreatedNotificationAsync(newInsertedJob.Job.JobId, cancellationToken);
            await AuditDmsCreationAsync(request, cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error while creating DMS for HistoricalJobId: {JobId}", request.JobId);
                return ServiceOperationResult.CreateWithFailure<bool>(ex.Message);
            }
            return ServiceOperationResult.CreateWithSuccess(true, "DMS created successfully.");
        }
        private async Task GrantSharePointPermissionsAsync((bool IsSuccess, Job Job, string BuName) newInsertedJob,
            CancellationToken cancellationToken)
        {
            try
            {
                var rnqPillarEmails = await _jobCommandRepository.GetRnQPillarEmailsByBusinessUnit(newInsertedJob.BuName, cancellationToken);

                var allQrmg = await _jobCommandRepository.GetQrmgEmails(cancellationToken);
                var jobsShare = _mapper.Map<WC.Shared.DTO.Job.Job>(newInsertedJob.Job);
                jobsShare.Bu = newInsertedJob.BuName;

                var (epEmails, elEmails, eqrEmails) = await _jobCommandRepository.GetJobRoleEmailsAsync(newInsertedJob.Job.JobId, cancellationToken);

                jobsShare.Ep = epEmails;
                jobsShare.El = elEmails;
                jobsShare.Eqr = eqrEmails;
                await _adminSharepointSync.EnsureJobStructureAndPermissionsAsync(
                    jobsShare,
                    allQrmg,
                    rnqPillarEmails);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while granting SharePoint permissions for JobId: {JobId}",
                    newInsertedJob.Job.JobId);
            }
        }
        private async Task SendDmsCreatedNotificationAsync(int jobId, CancellationToken cancellationToken)
        {
            try
            {
                var job = await _jobCommandRepository.GetJobAsync(jobId, cancellationToken);

                var (epEmail, allEmails) = await _jobCommandRepository.GetJobMembersEmailsAsync(jobId, cancellationToken);
                var epName = await _jobCommandRepository
                                 .ExtractFirstNameFromEmail(epEmail, cancellationToken)
                             ?? "EP";

                var recipients = allEmails
                    .Select(e => new Recipient
                    {
                        EmailAddress = new EmailAddress { Address = e }
                    })
                    .ToList();

                var templatePath = Path.Combine(_templateBasePath, "DmsCreatedNotification.html");

                var placeholders = new
                {
                    UserName = epName,
                    JobCode = job?.JobCode,
                    ClientName = job?.ClientName,
                    UniqueEdmsNumber = job?.Dmsrepositories.FirstOrDefault()?.Dmsnumber ?? string.Empty,
                    EdmsLink = _settings.Integrations.ApplicationUrl
                };
                await _emailNotificationService.SendJobEmailAsync(
                    recipients,
                    $"DMS Number ({job.Dmsrepositories.FirstOrDefault()?.Dmsnumber}) Created Successfully.",
                    templatePath,
                    placeholders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Error while sending DMS creation email for JobId: {JobId}",jobId);
            }
        }
        private async Task AuditDmsCreationAsync(CreateDmsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _mediator.Send(new AuditDocumentCommand
                {
                    JobId = request.JobId,
                    DocumentId = 0,
                    PerformedByUserId = request.LoggedInUserId,
                    ActionTimeStamp = DateTime.Now
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while auditing document for JobId: {JobId}",
                    request.JobId);
            }
        }


    }
}
