using MediatR;

using System.Transactions;

using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.IRepository;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class SaveDescriptionCommandHandler : IRequestHandler<SaveDescriptionCommand, ServiceOperationResult<bool>>
    {
        private readonly IJobCommandRepository _repository;

        public SaveDescriptionCommandHandler(IJobCommandRepository repository)
        {
            _repository = repository;
        }

        public async Task<ServiceOperationResult<bool>> Handle(SaveDescriptionCommand request, CancellationToken ct)
        {
            bool isSaved = false;
            using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                isSaved = await _repository.SaveDescriptionAsync(request.JobId, request.SectionId, request.Description, ct);
                await _repository.DeactivateSignOffsAsync(request.JobId, request.SectionId, ct);

                scope.Complete();
            }
                
            if (isSaved)
                return ServiceOperationResult.CreateWithSuccess(true, "Description saved successfully.");
            else
                return ServiceOperationResult.CreateWithFailure<bool>("Failed to save description.");
        }
    }

}
