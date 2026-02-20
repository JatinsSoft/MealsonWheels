using MediatR;

using WC.Shared.DTO.Team;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class GetJobMemberDetailsQuery : IRequest<ServiceOperationResult<GetJobMemberDetailsResponseDto>>
    {
        public int JobMemberId { get; set; }
    }
}
