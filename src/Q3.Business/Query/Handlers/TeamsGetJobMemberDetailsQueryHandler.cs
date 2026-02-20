using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Team;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Handlers
{
    public class TeamsGetJobMemberDetailsQueryHandler : IRequestHandler<GetJobMemberDetailsQuery, ServiceOperationResult<GetJobMemberDetailsResponseDto>>
    {
        private readonly ITeamsQueryRepository _repository;
        private readonly IMapper _mapper;

        public TeamsGetJobMemberDetailsQueryHandler(ITeamsQueryRepository repository, IMapper mapper)
        {
           _repository = repository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<GetJobMemberDetailsResponseDto>> Handle(GetJobMemberDetailsQuery request, CancellationToken cancellationToken)
        {
            var memberDetails = await _repository.GetJobMemberDetailsAsync(request.JobMemberId, cancellationToken);

            if (memberDetails == null)
                return ServiceOperationResult.CreateWithFailure<GetJobMemberDetailsResponseDto>(string.Empty);
            
            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<WC.Shared.DTO.Team.GetJobMemberDetailsResponseDto>(memberDetails));
        }
    }
}
