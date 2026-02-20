using AutoMapper;

using Azure.Core;

using MediatR;

using Microsoft.Extensions.Logging;

using Newtonsoft.Json;

using System.Net;

using System.Transactions;
using System.Web;

using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;

using WC.Data.Query.IRepository;
using WC.Data.Shared.Enums;
using WC.Integration.DTO;
using WC.Integration.IServices;
using WC.Integration.Query.Process;
using WC.Shared.CommonHelper;
using WC.Shared.Config;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class JobCommandHandler : IRequestHandler<AddSignOffCommand, ServiceOperationResult<bool>>
    {
        private readonly IJobCommandRepository _jobCommandRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ILogger<JobCommandHandler> _logger;
     


        public JobCommandHandler(IJobCommandRepository jobCommandRepository, IMapper mapper, IMediator mediator, ConfigurationOptions configurationOptions, IAuditLogRepository auditLogRepository,ILogger<JobCommandHandler> logger)
        {
            _jobCommandRepository = jobCommandRepository;
            _mapper = mapper;
            _mediator = mediator;
            _auditLogRepository = auditLogRepository;
            _logger = logger;

        }

        public async Task<ServiceOperationResult<bool>> Handle(AddSignOffCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting AddSignOffCommand handler for JobId: {JobId}, SectionId: {SectionId}", request.JobId, request.SectionId);
            int computedActionType = 0;
            string computedRemards = string.Empty;
            (bool IsSuccess, int RoleId) success = (false,0);

            using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                success = await _jobCommandRepository.AddSignOffAsync(_mapper.Map<SignOff>(request), cancellationToken);

                //close the job if this is the last signoff for final declaration section
                await CheckAndUpdateJobStatus(request, cancellationToken);

                scope.Complete();
            }



            if (success.RoleId == 1)
            {
                computedActionType = (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEP;
                computedRemards = $"Sign-off by EP on {DateTime.Now}";
            }
            if (success.RoleId == 2)
            {
                computedActionType = (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEL;
                computedRemards = $"Sign-off by EL on {DateTime.Now}";
            }
            else if (success.RoleId == 4)
            {
                computedActionType = (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEQR;
                computedRemards = $"Sign-off by EL on {DateTime.Now}";
            }
            else
            {
                computedActionType = (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEQR;
                computedRemards = $"No Sign Off allowed by RoleId {success.RoleId}";
            }
            if (success.IsSuccess)
            {
                await _mediator.Send(new AuditDocumentCommand
                {
                    ActionTypeId = computedActionType,
                    JobId = request.JobId,
                    SectionId = request.SectionId,
                    DocumentId = 1,
                    PerformedByUserId = request.LoggedInUserId,
                    ActionTimeStamp = DateTime.Now,
                    UserRoleId = success.RoleId,
                    Remarks = computedRemards
                }, cancellationToken);
            }
            return success.Item1
                ? ServiceOperationResult.CreateWithSuccess(true, "Sign-off added successfully.")
                : ServiceOperationResult.CreateWithFailure<bool>("Failed to insert sign-off record");
        }

        private async Task CheckAndUpdateJobStatus(AddSignOffCommand request, CancellationToken ct)
        {
            if (request.SectionId == (int)SectionEnums.FinalDeclaration || request.SectionId == (int)SectionEnums.Supplement)
            {
                await _jobCommandRepository.CloseJobAsync(request.JobId, request.SectionId, ct);

                var auditLog = new JobStatusHistoryAuditLog
                {
                    JobId = request.JobId,
                    JobStatusId = (int)JobStatusEnums.Close,
                    PerformedByUserId = request.LoggedInUserId,
                    RoleId = request.CurrentUserRoleId,
                    Timestamp = DateTime.Now,
                    Remark = $"Job closed on {DateTime.Now}"
                };
                await _auditLogRepository.AddJobStatusHistoryAuditLogAsync(auditLog, ct);
            }
        }
    }

    public class FinalDeclarationCommandHandler : IRequestHandler<FinalDeclarationCommand, ServiceOperationResult<bool>>
    {
        private readonly IJobCommandRepository _jobCommandRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public FinalDeclarationCommandHandler(IJobCommandRepository jobCommandRepository, IMapper mapper, IMediator mediator)
        {
            _jobCommandRepository = jobCommandRepository;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<ServiceOperationResult<bool>> Handle(FinalDeclarationCommand request, CancellationToken cancellationToken)
        {
            var success = await _jobCommandRepository.UpdateFinalDeclarationAsync(_mapper.Map<Job>(request), cancellationToken);
            if (success)
            {
                /*
                 * Audit log for final declaration update
                 */
                await _mediator.Send(new AuditDocumentCommand
                {
                    ActionTypeId = (int)AuditActionTypes.AuditLogActionTypeEnum.FinalDeclarationSignOff,
                    JobId = request.JobId,
                    DocumentId = 1,
                    PerformedByUserId = request.LoggedInUserId,
                    ActionTimeStamp = DateTime.Now,
                    UserRoleId = 1,
                    Remarks = $"Final declaration added on {DateTime.Now}"
                }, cancellationToken);
            }
            return success
                ? ServiceOperationResult.CreateWithSuccess(true, "Final declaration updated successfully.")
                : ServiceOperationResult.CreateWithFailure<bool>("Failed to update final declaration.");
        }


    }


    public class ReopenRequestDecisionHandler : IRequestHandler<ReopenRequestDecisionCommand, ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>>
    {
        private readonly IJobCommandRepository _jobCommandRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IEmailNotificationService _emailService;
        private readonly IAdminSharepointSync _adminSharepointSync;
        private readonly ILogger<ReopenRequestDecisionHandler> _logger;
        private readonly string _templateBasePath;
        private readonly ConfigurationOptions _settings;

        public ReopenRequestDecisionHandler(IJobCommandRepository jobCommandRepository, IEmailNotificationService emailService, ConfigurationOptions configurationOptions, IAuditLogRepository auditLogRepository, IAdminSharepointSync adminSharepointSync, ILogger<ReopenRequestDecisionHandler> logger)
        {
            _jobCommandRepository = jobCommandRepository;
            _auditLogRepository = auditLogRepository;
            _emailService = emailService;
            _adminSharepointSync = adminSharepointSync;
            _templateBasePath = Path.Combine(Directory.GetCurrentDirectory(), configurationOptions.TenantDetails.FolderDetails.EmailTemplatesPath);
            _logger = logger;
            _settings = configurationOptions;
        }

        public async Task<ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>> Handle(ReopenRequestDecisionCommand request, CancellationToken ct)
        {
            _logger.LogInformation("Starting ReopenRequestDecisionHandler handler for JobId: {JobId}", request.JobId);

            var reopenReq = await _jobCommandRepository.GetByJobIdAsync(request.JobId, ct);
            if (reopenReq == null)
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>("This request has been expired.");

            var job = await _jobCommandRepository.GetJobAsync(request.JobId, ct);
            if (job == null)
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>("Job not found.");
            // Fetch EP + team members 
            var (epEmail, allEmails) = await _jobCommandRepository.GetJobMembersEmailsAsync(job.JobId, ct);
            var epName = await _jobCommandRepository.ExtractFirstNameFromEmail(epEmail,ct) ?? "EP";

            var allRecipients = allEmails
                .Select(email => new Recipient { EmailAddress = new EmailAddress { Address = email } })
                .ToList();
            await _jobCommandRepository.DeleteReOpenDecisionToken(request.JobId, ct);
            if (request.IsApproved)
                return await HandleApprovalAsync(job, reopenReq, request, epName, allRecipients, ct);

            return await HandleRejectionAsync(job, reopenReq, request, epName, epEmail, ct);
        }


        // CASE 1: APPROVAL
        private async Task<ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>> HandleApprovalAsync(Job job, JobReopenRequest reopenReq, ReopenRequestDecisionCommand request, string epName, List<Recipient> allRecipients, CancellationToken ct)
        {
            _logger.LogInformation("Reopen Request Approved by RNQ for JobId: {JobId}", request.JobId);

            await using var transaction = await _jobCommandRepository.BeginTransactionAsync(ct);
            try
            {
                // 1️ Update Job status: Archived → Open and IsReopened = true in Jobs table
                await _jobCommandRepository.UpdateJobStatusToOpenAsync(job.JobId, request.LoggedInUserId, ct);

                // 2️ Update Reopen Request status in ReopenRequests table
                await _jobCommandRepository.UpdateReopenRequestAsync(reopenReq, null, (short)JobReopenActionTypeEnum.RequestApproved, request.LoggedInUserId, ct);

                // 3️ Add Audit Log for reopen in JobStatusHistoryAuditLogs table
                await _auditLogRepository.AddJobStatusAuditLogOnReopenAsync(job.JobId, request.LoggedInUserId, ct);

                // 4 Supplement section creation: for uploading new docs if job is reopened
                var (erpJobId, buName) = await _jobCommandRepository.GetErpJobIdAndBusinessUnitNameAsync(job.JobId);

                var isSupplementCreated = await _adminSharepointSync.EnsureSupplementSectionAsync(buName, erpJobId);

                if (isSupplementCreated && erpJobId!=null)
                {
                    // 5 Entry in [JobSectionMappings] table
                    var supplementUrl=_settings.TenantDetails.FolderDetails.RealtivePath + "/" + buName + "/" + erpJobId +"/" + "Supplement/";
                    
                    JobSectionMapping jobSectionMapping = new JobSectionMapping
                    {
                        JobId = job.JobId,
                        SectionId = (int)SectionEnums.Supplement,
                        RelativeUrlForUpload = supplementUrl,
                        CreatedAt = DateTime.Now
                    };
                    await _jobCommandRepository.CreateSupplementSectionAsync(jobSectionMapping, ct);

                    await transaction.CommitAsync(ct);

                    // 4️ Send Email to all Team
                   
                    string approveTemplatePath = Path.Combine(_templateBasePath, "ReopenRequestApproved.html");
                    var placeholders = new
                    {
                        UserName = epName,
                        Job = new { Code = job.JobCode },
                        ClientName=job.ClientName?? "Client",
                        DmsNumber = job.Dmsrepositories?.OrderByDescending(d => d.CreatedAt).FirstOrDefault()?.Dmsnumber ?? "DMSNumber"
                    };

                    await _emailService.SendJobEmailAsync(
                        allRecipients,
                       $"Request Approved – Re-opening of DMS ({job.Dmsrepositories.FirstOrDefault()?.Dmsnumber})",
                        approveTemplatePath,
                        placeholders
                    );

                    return ServiceOperationResult.CreateWithSuccess(
                            new WC.Shared.DTO.Job.ReopenDecisionResultDto
                            {
                                IsReopened = "true"
                            },
                               "Reopen request approved and email sent."
                            );
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Failed to approve reopen request: {ex.Message}");
            }

            return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Failed to approve reopen request");
        }



        //CASE 2: REJECTION  

        private async Task<ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>> HandleRejectionAsync(Job job, JobReopenRequest reopenReq, ReopenRequestDecisionCommand request, string epName, string epEmail, CancellationToken ct)
        {
            await _jobCommandRepository.UpdateReopenRequestAsync(reopenReq, request.RejectionReason, (short)JobReopenActionTypeEnum.RequestRejected, request.LoggedInUserId, ct);

            var rnqName = await  _jobCommandRepository.ExtractFirstNameFromEmail(request.LoggedInUserEmail,ct) ?? "R&Q Leader";
            _logger.LogInformation("Reopen Request Rejected by {RNQ} for JobId: {JobId}",rnqName, request.JobId);
            var epRecipient = new List<Recipient>();
            if (!string.IsNullOrEmpty(epEmail))
            {
                epRecipient.Add(new Recipient { EmailAddress = new EmailAddress { Address = epEmail } });
            }

            string rejectionTemplatePath = Path.Combine(_templateBasePath, "ReopenRequestRejected.html");
            var placeholders = new
            {
                UserName = epName,
                Job = new { Code = job.JobCode },
                RejectionReason = request.RejectionReason,
                RQLeaderName = rnqName,
                ClientName = job.ClientName ?? "Client",
                DmsNumber = job.Dmsrepositories?.OrderByDescending(d => d.CreatedAt).FirstOrDefault()?.Dmsnumber ?? "DMSNumber"


            };

            await _emailService.SendJobEmailAsync(
                epRecipient,
                $"Request Rejected – Re-opening of DMS ({job.Dmsrepositories.FirstOrDefault()?.Dmsnumber})",
                rejectionTemplatePath,
                placeholders
            );

            return ServiceOperationResult.CreateWithSuccess(
                        new WC.Shared.DTO.Job.ReopenDecisionResultDto
                        {
                            IsReopened = "false"
                        },
                        "Reopen request rejected and rejection reason saved."
            );
        }

        public class JobCommandHandler : IRequestHandler<AddDeliverableInterimSectionSignOffCommand, ServiceOperationResult<bool>>
        {
            private readonly IJobCommandRepository _jobCommandRepository;
            private readonly IFileQueryRepository _fileQueryRepository;

            private readonly IMapper _mapper;
            private readonly IMediator _mediator;

            public JobCommandHandler(IJobCommandRepository jobCommandRepository, IMapper mapper, IMediator mediator, IFileQueryRepository fileQueryRepository)
            {
                _jobCommandRepository = jobCommandRepository;
                _fileQueryRepository = fileQueryRepository;
                _mapper = mapper;
                _mediator = mediator;
            }

            public async Task<ServiceOperationResult<bool>> Handle(AddDeliverableInterimSectionSignOffCommand request, CancellationToken cancellationToken)
            {
                var document = await _fileQueryRepository.GetDocumentById(request.DocumentId, cancellationToken);

                if (document == null)
                {
                    return ServiceOperationResult.CreateWithFailure<bool>("Document does not exist.");
                }

                if (document.IsDeleted == true)
                {
                    return ServiceOperationResult.CreateWithFailure<bool>("Document is deleted. Sign-off not allowed.");
                }

                var signOffEntity = _mapper.Map<DeliverableInterimSectionSignOff>(request);

                signOffEntity.SignedAt = DateTime.Now;
                signOffEntity.IsActive = true;
                signOffEntity.SignedBy = request.LoggedInUserId;
                signOffEntity.RoleId = request.CurrentUserRoleId;

                var result = await _jobCommandRepository.AddDeliverableInterimSectionSignOffAsync(signOffEntity, cancellationToken);

                // Allowed roles for audit:
                var rolesAllowedForAudit = new[] { 1, 2, 4 };  // EP, EL, EQR

                if (result.IsSuccess)
                {
                    if (rolesAllowedForAudit.Contains(result.RoleId))
                    {
                        int actionType = result.RoleId switch
                        {
                            1 => (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEP,   // EP
                            2 => (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEL,   // EL
                            4 => (int)AuditActionTypes.AuditLogActionTypeEnum.SignOffByEQR,  // EQR
                            _ => 4
                        };

                        string remarks = $"Interim Deliverable Sign-off added for Document {request.DocumentId} by Role {result.RoleId}";

                        await _mediator.Send(new AuditDocumentCommand
                        {
                            ActionTypeId = actionType,
                            JobId = request.JobId,
                            SectionId = request.SectionId,
                            DocumentId = request.DocumentId,
                            PerformedByUserId = request.LoggedInUserId,
                            ActionTimeStamp = DateTime.Now,
                            UserRoleId = result.RoleId,
                            Remarks = remarks

                        }, cancellationToken);
                    }
                }



                return result.IsSuccess
                    ? ServiceOperationResult.CreateWithSuccess(true, "Sign-off added successfully.")
                    : ServiceOperationResult.CreateWithFailure<bool>("Failed to insert sign-off record.");
            }
        }


    }

    public class ReopenRequestDecisionEmailHandler : IRequestHandler<ReopenRequestDecisionEmailCommand, ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>>
    {
        private readonly IJobCommandRepository _jobCommandRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IEmailNotificationService _emailService;
        private readonly IAdminSharepointSync _adminSharepointSync;
        private readonly ILogger<ReopenRequestDecisionEmailHandler> _logger;
        private readonly string _templateBasePath;
        private readonly ConfigurationOptions _settings;

        public ReopenRequestDecisionEmailHandler(IJobCommandRepository jobCommandRepository, IEmailNotificationService emailService, ConfigurationOptions configurationOptions, IAuditLogRepository auditLogRepository, IAdminSharepointSync adminSharepointSync, ILogger<ReopenRequestDecisionEmailHandler> logger)
        {
            _jobCommandRepository = jobCommandRepository;
            _auditLogRepository = auditLogRepository;
            _emailService = emailService;
            _adminSharepointSync = adminSharepointSync;
            _templateBasePath = Path.Combine(Directory.GetCurrentDirectory(), configurationOptions.TenantDetails.FolderDetails.EmailTemplatesPath);
            _logger = logger;
            _settings = configurationOptions;
        }
            
        public async Task<ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>> Handle(ReopenRequestDecisionEmailCommand requestData, CancellationToken ct)
        {
            _logger.LogInformation("Starting ReopenRequestDecisionEmailHandler handler Email");
            string payloadRequest = string.Empty;
            string payloadDb = string.Empty;
            var loggedInUser = requestData.LoggedInUserEmail;
            requestData.Token = HttpUtility.UrlDecode(requestData.Token);

            var decryptRequest = MethodHelper.Decrypt(requestData.Token, _settings.Security.EncryptionKey, _settings.Security.HmacKey, out payloadRequest);
            if (!decryptRequest || string.IsNullOrEmpty(payloadRequest))
            {
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Invalid Token");
            }
            var requestDescision = MethodHelper.FromJsonStringToObject<WC.Shared.DTO.Job.ReOpenDecisionEmailDto>(payloadRequest);

            var rnqEmails = await _jobCommandRepository.GetRnQEmailsAsync(requestDescision.JobId, ct);
            if (rnqEmails == null || !rnqEmails.Contains(loggedInUser))
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Unauthorized User");
            }

            var dbtoken = await _jobCommandRepository.GetReOpenDecisionToken(requestData.Token, ct);
            var decryptTokenDb = MethodHelper.Decrypt(requestData.Token, _settings.Security.EncryptionKey, _settings.Security.HmacKey, out payloadDb);
            var dbDescision = MethodHelper.FromJsonStringToObject<WC.Shared.DTO.Job.ReOpenDecisionEmailDto>(payloadDb);

            if (dbtoken == null || string.IsNullOrEmpty(payloadDb) || decryptTokenDb == false)
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"No token found.");
            }
            // Check if the JobId is Same as sent in Token
            var isJobIdValid = dbDescision.JobId == requestDescision.JobId;
            if (!isJobIdValid)
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Invalid JobId.");
            }

            //Check the timestamp is within valid duration (48 hours)

            var tokenTime = requestDescision.TimeStamp;
            var currentTime = DateTime.Now;
            if (currentTime > tokenTime.AddHours(_settings.TenantDetails.AppOnlyFlow.EmailExpiryInHours))
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Email link Expired");
            }

            //check  if the Intended action is same as in token
            var isActionValid = dbDescision.Action == requestDescision.Action;
            if (!isActionValid)
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Invalid Action.");
            }

            //check if the Intended user is same as in token
            var isUserValid = dbDescision.IntendedUser == requestDescision.IntendedUser;
            if (!isUserValid)
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Invalid Intended User.");
            }

            var reopenReq = await _jobCommandRepository.GetByJobIdAsync(requestDescision.JobId, ct);
            if (reopenReq == null)
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>("This request has been expired.");
            }

            var job = await _jobCommandRepository.GetJobAsync(requestDescision.JobId, ct);
            if (job == null)
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>("Job not found.");
            }
            // Fetch EP + team members 
            var (epEmail, allEmails) = await _jobCommandRepository.GetJobMembersEmailsAsync(job.JobId, ct);
            var epName = await _jobCommandRepository.ExtractFirstNameFromEmail(epEmail, ct) ?? "EP";

            var allRecipients = allEmails
                .Select(email => new Recipient { EmailAddress = new EmailAddress { Address = email } })
                .ToList();
            var reopenRequestDecisionCommand  = new ReopenRequestDecisionCommand
            {
                JobId = requestDescision.JobId,
                IsApproved = requestDescision.Action,
                RejectionReason = (string.IsNullOrEmpty(requestData.RejectionReason)) ? string.Empty : requestData.RejectionReason  

            };
            if (!string.IsNullOrEmpty(requestData.Token))
            {
                await _jobCommandRepository.DeleteReOpenDecisionToken(requestDescision.JobId, ct);
            }
            if (requestDescision.Action)
                return await HandleApprovalAsync(job, reopenReq, reopenRequestDecisionCommand, epName, allRecipients, ct);

            return await HandleRejectionAsync(job, reopenReq, reopenRequestDecisionCommand, epName, epEmail, ct);
        }


        // CASE 1: APPROVAL
        private async Task<ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>> HandleApprovalAsync(Job job, JobReopenRequest reopenReq, ReopenRequestDecisionCommand request, string epName, List<Recipient> allRecipients, CancellationToken ct)
        {
            _logger.LogInformation("Reopen Request Approved by RNQ for JobId: {JobId}", request.JobId);

            await using var transaction = await _jobCommandRepository.BeginTransactionAsync(ct);
            try
            {
                // 1️ Update Job status: Archived → Open and IsReopened = true in Jobs table
                await _jobCommandRepository.UpdateJobStatusToOpenAsync(job.JobId, request.LoggedInUserId, ct);

                // 2️ Update Reopen Request status in ReopenRequests table
                await _jobCommandRepository.UpdateReopenRequestAsync(reopenReq, null, (short)JobReopenActionTypeEnum.RequestApproved, request.LoggedInUserId, ct);

                // 3️ Add Audit Log for reopen in JobStatusHistoryAuditLogs table
                await _auditLogRepository.AddJobStatusAuditLogOnReopenAsync(job.JobId, request.LoggedInUserId, ct);

                // 4 Supplement section creation: for uploading new docs if job is reopened
                var (erpJobId, buName) = await _jobCommandRepository.GetErpJobIdAndBusinessUnitNameAsync(job.JobId);

                var isSupplementCreated = await _adminSharepointSync.EnsureSupplementSectionAsync(buName, erpJobId);

                if (isSupplementCreated && erpJobId != null)
                {
                    // 5 Entry in [JobSectionMappings] table
                    var supplementUrl = _settings.TenantDetails.FolderDetails.RealtivePath + "/" + buName + "/" + erpJobId + "/" + "Supplement/";

                    JobSectionMapping jobSectionMapping = new JobSectionMapping
                    {
                        JobId = job.JobId,
                        SectionId = (int)SectionEnums.Supplement,
                        RelativeUrlForUpload = supplementUrl,
                        CreatedAt = DateTime.Now
                    };
                    await _jobCommandRepository.CreateSupplementSectionAsync(jobSectionMapping, ct);

                    await transaction.CommitAsync(ct);

                    // 4️ Send Email to all Team

                    string approveTemplatePath = Path.Combine(_templateBasePath, "ReopenRequestApproved.html");
                    var placeholders = new
                    {
                        UserName = epName,
                        Job = new { Code = job.JobCode },
                        ClientName = job.ClientName ?? "Client",
                        DmsNumber = job.Dmsrepositories?.OrderByDescending(d => d.CreatedAt).FirstOrDefault()?.Dmsnumber ?? "DMSNumber"
                    };

                    await _emailService.SendJobEmailAsync(
                        allRecipients,
                       $"Request Approved – Re-opening of DMS ({job.Dmsrepositories.FirstOrDefault()?.Dmsnumber})",
                        approveTemplatePath,
                        placeholders
                    );
                 
                    return ServiceOperationResult.CreateWithSuccess(
                            new WC.Shared.DTO.Job.ReopenDecisionResultDto
                            {
                                IsReopened = "true"
                            },
                               "Reopen request approved and email sent."
                            );
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Failed to approve reopen request: {ex.Message}");
            }

            return ServiceOperationResult.CreateWithFailure<WC.Shared.DTO.Job.ReopenDecisionResultDto>($"Failed to approve reopen request");
        }



        //CASE 2: REJECTION  

        private async Task<ServiceOperationResult<WC.Shared.DTO.Job.ReopenDecisionResultDto>> HandleRejectionAsync(Job job, JobReopenRequest reopenReq, ReopenRequestDecisionCommand request, string epName, string epEmail, CancellationToken ct)
        {
            await _jobCommandRepository.UpdateReopenRequestAsync(reopenReq, request.RejectionReason, (short)JobReopenActionTypeEnum.RequestRejected, request.LoggedInUserId, ct);

            var rnqName = await _jobCommandRepository.ExtractFirstNameFromEmail(request.LoggedInUserEmail, ct) ?? "R&Q Leader";
            _logger.LogInformation("Reopen Request Rejected by {RNQ} for JobId: {JobId}", rnqName, request.JobId);
            var epRecipient = new List<Recipient>();
            if (!string.IsNullOrEmpty(epEmail))
            {
                epRecipient.Add(new Recipient { EmailAddress = new EmailAddress { Address = epEmail } });
            }

            string rejectionTemplatePath = Path.Combine(_templateBasePath, "ReopenRequestRejected.html");
            var placeholders = new
            {
                UserName = epName,
                Job = new { Code = job.JobCode },
                RejectionReason = request.RejectionReason,
                RQLeaderName = rnqName,
                ClientName = job.ClientName ?? "Client",
                DmsNumber = job.Dmsrepositories?.OrderByDescending(d => d.CreatedAt).FirstOrDefault()?.Dmsnumber ?? "DMSNumber"


            };

            await _emailService.SendJobEmailAsync(
                epRecipient,
                $"Request Rejected – Re-opening of DMS ({job.Dmsrepositories.FirstOrDefault()?.Dmsnumber})",
                rejectionTemplatePath,
                placeholders
            );
           
            return ServiceOperationResult.CreateWithSuccess(
                        new WC.Shared.DTO.Job.ReopenDecisionResultDto
                        {
                            IsReopened = "false"
                        },
                        "Reopen request rejected and rejection reason saved."
            );
        }
    }

    public class CreateReopenRequestHandler : IRequestHandler<CreateReopenRequestCommand, ServiceOperationResult<bool>>
    {
        private readonly IJobCommandRepository _repo;
        private readonly IEmailNotificationService _emailService;
        private readonly string _templateBasePath;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ILogger<CreateReopenRequestHandler> _logger;
        private readonly ITeamCommandRepository _teamRepo;
        private readonly ConfigurationOptions _settings;

        public CreateReopenRequestHandler(
            IJobCommandRepository repo,
            IEmailNotificationService emailService,
            ConfigurationOptions configurationOptions, IAuditLogRepository auditLogRepository, ILogger<CreateReopenRequestHandler> logger, ITeamCommandRepository teamRepo)
        {
            _repo = repo;
            _emailService = emailService;
            _templateBasePath = Path.Combine(Directory.GetCurrentDirectory(), configurationOptions.TenantDetails.FolderDetails.EmailTemplatesPath);
            _auditLogRepository = auditLogRepository;
            _logger = logger;
            _teamRepo = teamRepo;
            _settings = configurationOptions;
        }

        public async Task<ServiceOperationResult<bool>> Handle(
            CreateReopenRequestCommand request,
            CancellationToken ct)
        {
            var job = await _repo.GetJobAsync(request.JobId, ct);

            if (job == null)
            {
                _logger.LogWarning("Invalid Job. Job not found for JobId: {JobId}", request.JobId);
                return ServiceOperationResult.CreateWithFailure<bool>("Invalid Job.");
            }
            _logger.LogInformation("Creating reopen request entity for JobId: {JobId}", request.JobId);


            var reopen = new JobReopenRequest
            {
                JobId = request.JobId,
                ReopenReason = request.ReopenReason,
                CreatedAt = DateTime.Now,
                CreatedBy = request.LoggedInUserId,
                CreatedByRoleId = request.CurrentUserRoleId,
                JobReopenActionTypeId = (short)JobReopenActionTypeEnum.RequestRaised
            };
            await using var transaction = await _repo.BeginTransactionAsync(ct);

            var result = await _repo.AddReopenRequestAsync(reopen, ct);

            if (!result)
            {
                _logger.LogError("Failed to save reopen request for JobId: {JobId}", request.JobId);
                return ServiceOperationResult.CreateWithFailure<bool>("Failed to save reopen request.");
            }
            _logger.LogInformation("Writing audit log for JobId: {JobId}", request.JobId);

            var loggedInUserName = await _teamRepo.GetUserNameByIdAsync(request.LoggedInUserId, ct);

            var auditLog = new ArchivedJobReopenRequestAuditLog
            {
                JobId = request.JobId,
                PerformedByUserId = request.LoggedInUserId,
                RoleId = request.CurrentUserRoleId,
                Remark = $"Reopen request raised by {loggedInUserName}",
                Timestamp = DateTime.Now
            };

            await _auditLogRepository.AddReopenRequestAuditLogAsync(auditLog, ct);

            await transaction.CommitAsync(ct);
            _logger.LogInformation("Fetching job member emails for JobId: {JobId}", request.JobId);

            var rnqEmail = await _repo.GetRnQEmailsAsync(job.JobId, ct);
            var epName = await _repo.ExtractFirstNameFromEmail(request.LoggedInUserEmail, ct) ?? "EP";
            var rnqName = await _repo.ExtractFirstNameFromEmail(rnqEmail.FirstOrDefault(), ct) ?? "Rnq";
            string templatePath = Path.Combine(_templateBasePath, "ReopenRequestRaised.html");

            #region ----------------Rejection/Approval Email ---------------
            var approval = new WC.Shared.DTO.Job.ReOpenDecisionEmailDto
            {
                JobId = job.JobId,
                TimeStamp = DateTime.Now,
                IntendedUser = rnqName,
                Action = true
            };

            string jsonApproval = JsonConvert.SerializeObject(approval);

            var rejection = new WC.Shared.DTO.Job.ReOpenDecisionEmailDto
            {
                JobId = job.JobId,
                TimeStamp = DateTime.Now,
                IntendedUser = rnqName,
                Action = false
            };
            string jsonRejection = JsonConvert.SerializeObject(rejection);

            string cipherApproval = MethodHelper.Encrypt(jsonApproval, _settings.Security.EncryptionKey, _settings.Security.HmacKey);
            string urlSafeTokenApproval = HttpUtility.UrlEncode(cipherApproval);

            string cipherRejection = MethodHelper.Encrypt(jsonRejection, _settings.Security.EncryptionKey, _settings.Security.HmacKey);
            string urlSafeTokenRejection = HttpUtility.UrlEncode(cipherRejection);

            //Save into DB
            await _repo.SaveReopenDecisionEmail(job.JobId, approval.TimeStamp, cipherApproval, ct);
            await _repo.SaveReopenDecisionEmail(job.JobId, rejection.TimeStamp, cipherRejection, ct);

            #endregion -------------End----------------------

            var placeholders = new
            {
                JobCode = job.JobCode,
                RnqName = rnqName,
                RequestedBy = epName,
                Reason = request.ReopenReason,
                Date = DateTime.Now.ToString("dd-MMM-yyyy"),
                ClientName = job.ClientName ?? "Client",
                DmsNumber = job.Dmsrepositories?.OrderByDescending(d => d.CreatedAt).FirstOrDefault()?.Dmsnumber ?? "DMSNumber",
                ApproveUrl = $"{_settings.TenantDetails.AppOnlyFlow.FrontEndUrl}verify?decision={urlSafeTokenApproval}&type=true",
                RejectUrl = $"{_settings.TenantDetails.AppOnlyFlow.FrontEndUrl}verify?decision={urlSafeTokenRejection}&type=false"

            };

            
            var recipients = rnqEmail
            .Select(email => new Recipient
            {
                EmailAddress = new EmailAddress { Address = email }
            })
            .ToList();

            await _emailService.SendJobEmailAsync(
                recipients,
                $"Approval Required – Request to Re-open DMS ({job.Dmsrepositories.FirstOrDefault()?.Dmsnumber})",
                templatePath,
                placeholders
            );
            _logger.LogInformation("Reopen request successfully completed for JobId: {JobId}", request.JobId);
            return ServiceOperationResult.CreateWithSuccess(true, "Reopen request submitted to R&Q successfully.");
        }

    }
}




