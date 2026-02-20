using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Shared.DTO.Dashboard;
using WC.Shared.OperationResult;

using WC.Shared.DTO.Pagination;
using WC.Data.Query.IRepository;
using SharedNamespace = WC.Shared.DTO;

namespace WC.Business.Query.Handlers
{
    public class ArchiveDashboardHandler :  IRequestHandler<ArchiveDashboardQuery, ServiceOperationPaginatedResult<List<ArchiveDashboardResponseDto>, PaginationInformationDto>>
    {
        private readonly IDashboardQueryRepository _repo;
        private readonly IMapper _mapper;

        public ArchiveDashboardHandler(IDashboardQueryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ServiceOperationPaginatedResult<List<ArchiveDashboardResponseDto>, PaginationInformationDto>> Handle(ArchiveDashboardQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetArchiveDashboardData(_mapper.Map<WC.Data.Query.Dto.Dashboard.ArchiveDashboardRequestDto>(request), cancellationToken);

            return ServiceOperationPaginatedResult.CreateWithSuccess( _mapper.Map<List<SharedNamespace.Dashboard.ArchiveDashboardResponseDto>>(data.Item1),
                   _mapper.Map<SharedNamespace.Pagination.PaginationInformationDto>(data.Item2)
            );
        }
    }

}
