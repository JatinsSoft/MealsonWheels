using MediatR;
using WC.Data.Query.Admin;
using WC.Data.Query.Dto.Admin;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class GuidanceContentGridListQuery : IRequest<ServiceOperationResult<List<GuidanceContentDto>>>
    {
        public int? BusinessUnitID { get; set; }
        public int? SectionId { get; set; }
    }

    public class GuidanceContentByIdQuery : IRequest<ServiceOperationResult<GuidanceContentDto?>>
    {
        public int BusinessUnitId { get; set; }
        public GuidanceContentByIdQuery(int businessUnitId)
        {
            BusinessUnitId = businessUnitId;
        }
    }

    public class SearchUserQuery : IRequest<ServiceOperationResult<List<UserSearchResultDto>>>
    {
        public int RoleId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
    }

    public class GetUserRoleListQuery : IRequest<ServiceOperationPaginatedResult<List<UserRoleListDto>, PaginationInformationDto>>
    {
        public int? RoleId { get; set; }
        public string? Name { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortingColumn { get; set; }
        public string? SortingDirection { get; set; }

    }
}
