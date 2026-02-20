using MediatR;

using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.IRepository;
using WC.Shared.CommonHelper;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class UpdateGuidanceContentHandler : IRequestHandler<UpdateGuidanceContentCommand, ServiceOperationResult<string>>
    {
        private readonly IAdminCommandRepository _repository;
        private readonly IMediator _mediator;

        public UpdateGuidanceContentHandler(IAdminCommandRepository repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<ServiceOperationResult<string>> Handle(UpdateGuidanceContentCommand request, CancellationToken cancellationToken)
        {
            var result = new ServiceOperationResult<string>();
            var rows = await _repository.UpdateGuidanceContentByBusinessUnitAsync(request.BusinessUnitId, request.Content, request.LoggedInUserId);
            if (rows.RowsAffected > 0)
            {
                result.Success = true;
                result.SuccessMessage = AppConstants.Admin.ContentUpdatedSuccessfully;
                foreach (var row in rows.AuditList)
                {
                    await _mediator.Send(new AdminAuditLogGuidanceContentCommand
                    {
                        BusinessUnitId = request.BusinessUnitId,
                        OldDescription = row.PreContent,
                        SectionId = row.SectionId,
                        NewDescription = request.Content,
                        CreatedAt = DateTime.Now,
                        CreatedBy = request.LoggedInUserId
                    }, cancellationToken);
                }
            }
            else
            {
                result.Success = false;
                result.SuccessMessage = $"{AppConstants.Admin.NoRecordFound} {request.BusinessUnitId}";
            }
            return result;
        }
    }
}
