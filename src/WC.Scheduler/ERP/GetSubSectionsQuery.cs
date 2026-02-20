using MediatR;

using WC.Shared.OperationResult;

namespace WC.Scheduler.ERP
{
    public record GetSubSectionsQuery : IRequest<ServiceOperationResult<List<string>>>
    {
    }
}
