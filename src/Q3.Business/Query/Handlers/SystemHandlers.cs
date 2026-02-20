using AutoMapper;

using MediatR;

using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Admin;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Handlers
{
    public class GetBusinessUnitDropdownHandler : IRequestHandler<GetBusinessUnitDropdownQuery, ServiceOperationResult<List<BusinessUnitDto>>>
    {
        private readonly ISystemQueryRepository _repo;
        private readonly IMapper _mapper;

        public GetBusinessUnitDropdownHandler(ISystemQueryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<ServiceOperationResult<List<BusinessUnitDto>>> Handle(GetBusinessUnitDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetBusinessUnitDropdownAsync();

            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<List<BusinessUnitDto>>(data));
        }
    }

    public class GetSectionUnitDropdownHandler : IRequestHandler<GetSectionUnitDropdownQuery, ServiceOperationResult<List<SectionDto>>>
    {
        private readonly ISystemQueryRepository _repo;
        private readonly IMapper _mapper;

        public GetSectionUnitDropdownHandler(ISystemQueryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<ServiceOperationResult<List<SectionDto>>> Handle(GetSectionUnitDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetSectionDropdownAsync();

            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<List<SectionDto>>(data));
        }
    }

    public class GetSolutionDropdownHandler : IRequestHandler<GetSolutionUnitDropdownQuery, ServiceOperationResult<List<string?>>>
    {
        private readonly ISystemQueryRepository _repo;

        public GetSolutionDropdownHandler(ISystemQueryRepository repo)
        {
            _repo = repo;
        }

        public async Task<ServiceOperationResult<List<string?>>> Handle(GetSolutionUnitDropdownQuery request, CancellationToken ct)
        {

            return ServiceOperationResult.CreateWithSuccess(await _repo.GetSolutionDropdownAsync(ct));
        }
    }
}
