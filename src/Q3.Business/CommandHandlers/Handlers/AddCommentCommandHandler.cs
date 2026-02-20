using AutoMapper;
using MediatR;
using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.IRepository;
using WC.Shared.OperationResult;
using WC.Data.Command.Entities;
using WC.Shared.Enums;
using WC.Data.Shared.Enums;
using WC.Data.Command.Dto;


namespace WC.Business.CommandHandlers.Handlers
{
    public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, ServiceOperationResult<bool>>
    {
        private readonly IJobCommandRepository _repo;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public AddCommentCommandHandler(IJobCommandRepository repo, IMapper mapper, IMediator mediator)
        {
            _repo = repo;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<ServiceOperationResult<bool>> Handle(AddCommentCommand request, CancellationToken cancellationToken)
        {
            bool result = await _repo.AddCommentAsync(_mapper.Map<Comment>(request), cancellationToken);
            if (result)
            {
                /*
                 * Audit Log for Adding Comment
                 */
                await _mediator.Send(new AuditDocumentCommand
                {
                    ActionTypeId = (int)AuditActionTypes.AuditLogActionTypeEnum.AddComment,
                    JobId = request.JobId,
                    SectionId = request.SectionId,
                    DocumentId = request.ParentCommentId,
                    PerformedByUserId = request.LoggedInUserId,
                    ActionTimeStamp = DateTime.Now,
                    UserRoleId = request.CurrentUserRoleId,
                    Remarks = $"Comment - '{request.CommentText}' Added on { DateTime.Now}"
                }, cancellationToken);
            }
            return result
                ? ServiceOperationResult.CreateWithSuccess(true, "Comment added successfully.")
                : ServiceOperationResult.CreateWithFailure<bool>("Failed to add comment or invalid job/section.");
        }


        public class DeleteCommentCommandHandler : IRequestHandler<DeleteCommentCommand, ServiceOperationResult<bool>>
        {
            private readonly IJobCommandRepository _jobCommandRepository;
            private readonly IMediator _mediator;

            public DeleteCommentCommandHandler(
                IJobCommandRepository repo,
                IMediator mediator)
            {
                _jobCommandRepository = repo;
                _mediator = mediator;
            }

            public async Task<ServiceOperationResult<bool>> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
            {
                var result = await _jobCommandRepository.DeleteCommentAsync(request.JobId, request.SectionId, request.CommentId, request.LoggedInUserId, cancellationToken);

                if (!result)
                {
                    return ServiceOperationResult.CreateWithFailure<bool>("Comment not found or already deleted.");
                }

                //  Audit Log
                await _mediator.Send(new AuditDocumentCommand
                {
                    ActionTypeId = (int)AuditActionTypes.AuditLogActionTypeEnum.DeleteComment,
                    JobId = request.JobId,
                    SectionId = request.SectionId,
                    DocumentId = request.CommentId,
                    PerformedByUserId = request.LoggedInUserId,
                    ActionTimeStamp = DateTime.Now,
                    UserRoleId = request.CurrentUserRoleId,
                    Remarks = $"Comment {request.CommentId} deleted on { DateTime.Now} "
                }, cancellationToken);

                return ServiceOperationResult
                    .CreateWithSuccess(true, "Comment deleted successfully.");
            }
        }

        public class EditCommentCommandHandler: IRequestHandler<EditCommentCommand, ServiceOperationResult<bool>>
        {
            private readonly IJobCommandRepository _jobCommandRepository;
            private readonly IMediator _mediator;
            private readonly IMapper _mapper;

            public EditCommentCommandHandler( IJobCommandRepository jobCommandRepository, IMediator mediator, IMapper mapper)
            {
                _jobCommandRepository = jobCommandRepository;
                _mediator = mediator;
                _mapper = mapper;
            }

            public async Task<ServiceOperationResult<bool>> Handle(EditCommentCommand request, CancellationToken cancellationToken)
            {
                var dto = _mapper.Map<EditCommentRequestDto>(request);
                var result = await _jobCommandRepository.EditCommentAsync(dto, cancellationToken);
                if (!result)
                {
                    return ServiceOperationResult.CreateWithFailure<bool>("Comment or reply not found or you are not authorized.");
                }

                await _jobCommandRepository.DeactivateSignOffsAsync( request.JobId,  request.SectionId, cancellationToken);

                foreach (var item in request.Items)
                {
                    await _mediator.Send(new AuditDocumentCommand
                    {
                        ActionTypeId = (int)AuditActionTypes.AuditLogActionTypeEnum.EditComment,
                        JobId = request.JobId,
                        SectionId = request.SectionId,
                        DocumentId = item.CommentId,
                        PerformedByUserId = request.LoggedInUserId,
                        ActionTimeStamp = DateTime.Now,
                        UserRoleId = request.CurrentUserRoleId,
                        Remarks = $"Comment - {item.CommentId} edited on {DateTime.Now}"

                    }, cancellationToken);
                }
             
                return ServiceOperationResult.CreateWithSuccess(true, "Comment updated successfully.");
            }
        }


    }
}


