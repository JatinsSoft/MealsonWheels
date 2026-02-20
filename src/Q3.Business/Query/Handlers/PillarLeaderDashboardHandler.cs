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
    public class PillarLeaderDashboardHandler : IRequestHandler<PillarLeaderDashboardQuery, ServiceOperationPaginatedResult<List<SharedNamespace.Dashboard.PillarLeaderDashboardResponseDto>, SharedNamespace.Pagination.PaginationInformationDto>>
    {
        private readonly IDashboardQueryRepository _repo;
        private readonly IMapper _mapper;

        public PillarLeaderDashboardHandler(IDashboardQueryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ServiceOperationPaginatedResult<List<PillarLeaderDashboardResponseDto>, PaginationInformationDto>> Handle(PillarLeaderDashboardQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetPillarLeaderDashboardData(_mapper.Map<WC.Data.Query.Dto.Dashboard.PillarLeaderDashboardRequestDto>(request), cancellationToken);
            return ServiceOperationPaginatedResult.CreateWithSuccess(_mapper.Map<List<SharedNamespace.Dashboard.PillarLeaderDashboardResponseDto>>(data.Item1), _mapper.Map<SharedNamespace.Pagination.PaginationInformationDto>(data.Item2));
        }
    }
}
