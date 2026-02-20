using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.Dto.Dashboard;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Dashboard;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

using SharedNamespace = WC.Shared.DTO;

namespace WC.Business.Query.Handlers
{
    public class QrmgDashboardHandler : IRequestHandler<QrmgDashboardQuery, ServiceOperationPaginatedResult<List<SharedNamespace.Dashboard.QrmgDashboardResponseDto>, SharedNamespace.Pagination.PaginationInformationDto>>
    {
        private readonly IDashboardQueryRepository _repo;
        private readonly IMapper _mapper;

        public QrmgDashboardHandler(IDashboardQueryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ServiceOperationPaginatedResult<List<SharedNamespace.Dashboard.QrmgDashboardResponseDto>, SharedNamespace.Pagination.PaginationInformationDto>> Handle(QrmgDashboardQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetQrmgDashboardData(_mapper.Map<WC.Data.Query.Dto.Dashboard.QrmgDashboardRequestDto>(request), cancellationToken);
            return ServiceOperationPaginatedResult.CreateWithSuccess(_mapper.Map<List<SharedNamespace.Dashboard.QrmgDashboardResponseDto>>(data.Item1), _mapper.Map<SharedNamespace.Pagination.PaginationInformationDto> (data.Item2));
        }
    }
}
