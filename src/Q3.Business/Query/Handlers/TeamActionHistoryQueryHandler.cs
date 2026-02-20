using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Job;
using WC.Shared.OperationResult;


namespace WC.Business.Query.Handlers
{
    public class TeamActionHistoryQueryHandler : IRequestHandler<GetActionHistoryQuery, ServiceOperationResult<List<TeamActionHistoryDto>>>
    {
        private readonly ITeamsQueryRepository _teamsQueryRepository;
        private readonly IMapper _mapper;

        public TeamActionHistoryQueryHandler(ITeamsQueryRepository teamsQueryRepository, IMapper mapper)
        {
            _teamsQueryRepository = teamsQueryRepository;
            _mapper = mapper;
        }

     
        public async Task<ServiceOperationResult<List<TeamActionHistoryDto>>> Handle(GetActionHistoryQuery request, CancellationToken cancellationToken)
        {

            var result =  await _teamsQueryRepository.GetActionHistory(request.JobMemberId, cancellationToken);

            if (result.Count == 0)
                return ServiceOperationResult.CreateWithFailure<List<TeamActionHistoryDto>>("No History found");

            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<List<TeamActionHistoryDto>>(result));
        }
    }
}
