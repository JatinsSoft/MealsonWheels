using AutoMapper;

using MediatR;

using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Dashboard;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

using SharedNamespace = WC.Shared.DTO;

namespace WC.Business.Query.Handlers
{
    public class EngagementDashboardHandler : IRequestHandler<EngagementDashboardQuery, ServiceOperationPaginatedResult<List<SharedNamespace.Dashboard.EngagementDashboardResponseDto>, SharedNamespace.Pagination.PaginationInformationDto>>
    {
        private readonly IDashboardQueryRepository _repo;
        private readonly IMapper _mapper;

        public EngagementDashboardHandler(IDashboardQueryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ServiceOperationPaginatedResult<List<EngagementDashboardResponseDto>, PaginationInformationDto>> Handle(EngagementDashboardQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetEngagementDashboardData(_mapper.Map<WC.Data.Query.Dto.Dashboard.EngagementDashboardRequestDto>(request), cancellationToken);
            return ServiceOperationPaginatedResult.CreateWithSuccess(_mapper.Map<List<SharedNamespace.Dashboard.EngagementDashboardResponseDto>>(data.Item1), _mapper.Map<SharedNamespace.Pagination.PaginationInformationDto>(data.Item2));
        }
    }
}
