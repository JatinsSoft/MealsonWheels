using MediatR;

using WC.Shared.Command.Abstractions;
using WC.Shared.DTO.Dashboard;
using WC.Shared.DTO.Pagination;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class PillarLeaderDashboardQuery : BaseCommand, IRequest<ServiceOperationPaginatedResult<List<PillarLeaderDashboardResponseDto>, PaginationInformationDto>>
    {
        public string? JobCode { get; set; }
        public string? ClientName { get; set; }
        public string? EngagementPartner { get; set; }
        public string? Solution { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string? SortingColumn { get; set; }
        public string? SortingDirection { get; set; }
    }
}
