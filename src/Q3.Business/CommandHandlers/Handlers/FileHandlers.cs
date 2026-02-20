using MediatR;

using Microsoft.AspNetCore.Http;

using WC.Business.CommandHandlers.Commands;
using WC.Business.CommandHandlers.IBusinessServices;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Files;
using WC.Shared.OperationResult;
using WC.Data.Shared.Enums;

using static WC.Shared.Enums.Enum;
using System.Collections.Generic;
using System.Transactions;

namespace WC.Business.CommandHandlers.Handlers
{
    public class FileHandlers
    {
        public class UploadFilesCommandHandler : IRequestHandler<UploadFilesCommand, ServiceOperationResult<UploadFilesResultDto>>
        {
            private readonly ISharePointService _service;
            private readonly IFileQueryRepository _fileQueryRepository;
            private readonly IFileCommandRepository _fileCommandRepository;
            private readonly IMediator _mediator;

            public UploadFilesCommandHandler(ISharePointService service, IFileQueryRepository fileQueryRepository, IFileCommandRepository fileCommandRepository, IMediator mediator)
            {
                _service = service;
                _fileQueryRepository = fileQueryRepository;
                _fileCommandRepository = fileCommandRepository;
                _mediator = mediator;
            }

            public async Task<ServiceOperationResult<UploadFilesResultDto>> Handle(UploadFilesCommand request, CancellationToken ct)
            {
                var result = new UploadFilesResultDto();
                List<Document> uploadedDocuments = new List<Document>();
                var folderPath = await _fileQueryRepository.GetFilePathForUpload(request.JobId, request.SectionId, request.SubsectionId, ct);

                if (string.IsNullOrWhiteSpace(folderPath))
                {
                    return ServiceOperationResult.CreateWithFailure<UploadFilesResultDto>(FileOperations.FolderNotFound.GetDescription());
                }

                //get all documents in section/subsection 
                var documents = await _fileQueryRepository.GetAllDocumentsBySectionAndSubsectionId(request.JobId, request.SectionId, request.SubsectionId, ct);
                var fileNames = documents.Select(x => x.FileName);

                foreach (var file in request.Files)
                {
                    if (fileNames.Any(x => x.Equals(file.FileName, StringComparison.InvariantCultureIgnoreCase)))
                    {
                        result.FailedFiles.Add(file.FileName);
                        continue;
                    }

                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms, ct);
                    ms.Position = 0;

                    bool success = await _service.UploadFileAsync(folderPath, file.FileName, ms);
                    if (success)
                    {
                        result.UploadedFiles.Add(file.FileName);
                        uploadedDocuments.Add(GetDocumentDetails(request, folderPath, file, DateTime.Now));
                    }
                    else
                    {
                        result.FailedFiles.Add(file.FileName);
                    }
                }

                //save document details in db
                if (uploadedDocuments.Any())
                {
                    await _fileCommandRepository.SaveUploadedDocumentDetails(uploadedDocuments, ct);
                    var documentIds = string.Join(",", uploadedDocuments.Select(n => n.DocumentId.ToString()));
                    await _mediator.Send(new AuditDocumentCommand
                    {
                        ActionTypeId = (int)AuditActionTypes.AuditLogActionTypeEnum.UploadDocument,
                        JobId = request.JobId,
                        SectionId = request.SectionId,
                        PerformedByUserId = request.LoggedInUserId,
                        ActionTimeStamp = DateTime.Now,
                        UserRoleId = request.CurrentUserRoleId,
                        Remarks = $"Files with id(s) {documentIds} uploaded to {folderPath} on {DateTime.Now}"
                    }, ct);
                }

                return ServiceOperationResult.CreateWithSuccess(result, result.FailedFiles.Count == request.Files.ToList().Count ? string.Empty : FileOperations.FileUploadedSuccessfully.GetDescription());
            }

            private Document GetDocumentDetails(UploadFilesCommand request, string folderPath, IFormFile file, DateTime uploadedAt)
            {
                return new Document
                {
                    FileName = file.FileName,
                    JobId = request.JobId,
                    RelativeFolderUrl = $"{folderPath}/",
                    SectionId = request.SectionId,
                    SubsectionId = request.SubsectionId,
                    Remark = request.Remark,
                    UploadedAt = uploadedAt,
                    UploadedBy = request.LoggedInUserId 
                };
            }
        }

        public class DeleteFileCommandHandler : IRequestHandler<DeleteFilesCommand, ServiceOperationResult<bool>>
        {
            private readonly ISharePointService _service;
            private readonly IFileQueryRepository _fileQueryRepository;
            private readonly IFileCommandRepository _fileCommandRepository;
            private readonly IJobCommandRepository _jobCommandRepository;
            private readonly IMediator _mediator;

            public DeleteFileCommandHandler(ISharePointService service, IFileQueryRepository fileQueryRepository, IFileCommandRepository fileCommandRepository, IMediator mediator, IJobCommandRepository jobCommandRepository)
            {
                _service = service;
                _fileQueryRepository = fileQueryRepository;
                _fileCommandRepository = fileCommandRepository;
                _mediator = mediator;
                _jobCommandRepository = jobCommandRepository;
            }

            public async Task<ServiceOperationResult<bool>> Handle(DeleteFilesCommand request, CancellationToken ct)
            {
                var documentDetails = await _fileQueryRepository.GetDocumentById(request.DocumentId, ct);

                if (documentDetails == null)
                {
                    return ServiceOperationResult.CreateWithFailure<bool>(FileOperations.FileDetailsNotFound.GetDescription());
                }

                var documentPath = $"{documentDetails.RelativeFolderUrl}{documentDetails.FileName}" ?? string.Empty;

                if (!string.IsNullOrEmpty(documentPath))
                {
                    var isDocumentDeletedFromSharepoint = await _service.DeleteFileAsync(documentPath);

                    if (isDocumentDeletedFromSharepoint)
                    {
                        using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            await _fileCommandRepository.SoftDeleteDocument(request.DocumentId, request.LoggedInUserId, ct);
                            await _jobCommandRepository.DeactivateDocumentLevelSignOffsAsync(request.DocumentId, ct);
                            await _mediator.Send(new AuditDocumentCommand
                            {
                                ActionTypeId = (int)AuditActionTypes.AuditLogActionTypeEnum.DeleteDocument,
                                JobId = documentDetails.JobId,
                                SectionId = documentDetails.SectionId,
                                DocumentId = request.DocumentId,
                                PerformedByUserId = request.LoggedInUserId,
                                ActionTimeStamp = DateTime.Now,
                                UserRoleId = request.CurrentUserRoleId,
                                Remarks = $"File deleted on {DateTime.Now}"
                            }, ct);

                            scope.Complete();
                        }
                            
                        return ServiceOperationResult.CreateWithSuccess(true, FileOperations.FileDeletedSuccessfully.GetDescription());
                    }

                    return ServiceOperationResult.CreateWithFailure<bool>(FileOperations.FileNotDeletedSharepoint.GetDescription());
                }

                return ServiceOperationResult.CreateWithFailure<bool>(FileOperations.FilePathEmpty.GetDescription());
            }
        }
    }
}
