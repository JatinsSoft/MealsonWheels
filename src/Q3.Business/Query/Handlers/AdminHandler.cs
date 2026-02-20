using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.Admin;
using WC.Data.Query.Dto.Admin;
using WC.Data.Query.IRepository;
using WC.Shared.CommonHelper;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Handlers
{
    public class GetGuidanceContentGridListHandler : IRequestHandler<GuidanceContentGridListQuery, ServiceOperationResult<List<GuidanceContentDto>>>
    {
        private readonly IAdminQueryRepository _repo;

        public GetGuidanceContentGridListHandler(IAdminQueryRepository repo)
        {
            _repo = repo;
        }
        public async Task<ServiceOperationResult<List<GuidanceContentDto>>> Handle(GuidanceContentGridListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repo.GetGuidanceContentGridListAsync(request.BusinessUnitID, request.SectionId);
            return ServiceOperationResult.CreateWithSuccess(data);
        }
    }
    public class GetGuidanceContentByIdHandler : IRequestHandler<GuidanceContentByIdQuery, ServiceOperationResult<GuidanceContentDto?>>
    {
        private readonly IAdminQueryRepository _repository;

        public GetGuidanceContentByIdHandler(IAdminQueryRepository repository)
        {
            _repository = repository;
        }

        public async Task<ServiceOperationResult<GuidanceContentDto?>> Handle(GuidanceContentByIdQuery request, CancellationToken cancellationToken)
        {
            return ServiceOperationResult.CreateWithSuccess(await _repository.GetGuidanceContentByIdAsync(request.BusinessUnitId));
        }
    }

    public class SearchUserQueryHandler : IRequestHandler<SearchUserQuery, ServiceOperationResult<List<UserSearchResultDto>>>
    {
        private readonly IAdminQueryRepository _repository;
        public SearchUserQueryHandler(IAdminQueryRepository repository)
        {
            _repository = repository;
        }
        public async Task<ServiceOperationResult<List<UserSearchResultDto>>> Handle(SearchUserQuery request, CancellationToken cancellationToken)
        {
            
            var users = await _repository.SearchUsersAsync(request.RoleId, request.Name, request.Email, cancellationToken);
            if (users.Any())
            {
                return ServiceOperationResult.CreateWithSuccess(users);
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<List<UserSearchResultDto>>(AppConstants.Admin.NotFound);
            }
        }
    }


    public class GetUserRoleListHandler : IRequestHandler<GetUserRoleListQuery, ServiceOperationPaginatedResult<List<UserRoleListDto>, PaginationInformationDto>>
    {
        private readonly IAdminQueryRepository _repository;
        private readonly IMapper _mapper;

        public GetUserRoleListHandler(IAdminQueryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationPaginatedResult<List<UserRoleListDto>, PaginationInformationDto>> Handle(GetUserRoleListQuery request, CancellationToken cancellationToken)
        {
            var queryRessult = await _repository.GetUserRolesListAsync(_mapper.Map<AdminUserListRequestDto>(request), cancellationToken);
            return ServiceOperationPaginatedResult.CreateWithSuccess(_mapper.Map<List<UserRoleListDto>>(queryRessult.UserList), _mapper.Map<PaginationInformationDto>(queryRessult.PaginationInformation));
        }

    }
}
