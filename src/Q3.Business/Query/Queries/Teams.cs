using MediatR;

using WC.Shared.DTO.Job;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class GetJobMembersQuery : IRequest<ServiceOperationPaginatedResult<List<JobMemberDto>, PaginationInformationDto>>
    {
        public int JobId { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortingColumn { get; set; }
        public string? SortingDirection { get; set; }

    }
}
