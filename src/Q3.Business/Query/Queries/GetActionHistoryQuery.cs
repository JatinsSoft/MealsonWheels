using MediatR;
using WC.Shared.DTO.Job;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class GetActionHistoryQuery : IRequest<ServiceOperationResult<List<TeamActionHistoryDto>>>
    {
        public int JobMemberId { get; set; }
    }
}
