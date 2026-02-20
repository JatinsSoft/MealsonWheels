using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Job;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Handlers
{
    public class TeamsHandler : IRequestHandler<GetJobMembersQuery, ServiceOperationPaginatedResult<List<JobMemberDto>, PaginationInformationDto>>
    {
        private readonly ITeamsQueryRepository _repository;
        private readonly IMapper _mapper;

        public TeamsHandler(ITeamsQueryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationPaginatedResult<List<JobMemberDto>, PaginationInformationDto>> Handle(GetJobMembersQuery request, CancellationToken cancellationToken)
        {
            var jobMembersResult = await _repository.GetJobMembersByJobIdAsync(_mapper.Map<WC.Data.DTO.Job.GetJobMembersRequestDto>(request), cancellationToken);
            var mappedList =  _mapper.Map<List<WC.Shared.DTO.Job.JobMemberDto>>(jobMembersResult.MembersList);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mappedList, _mapper.Map<PaginationInformationDto>(jobMembersResult.Pagination));
        }
    }
}
