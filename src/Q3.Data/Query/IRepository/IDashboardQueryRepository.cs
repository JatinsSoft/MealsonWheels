using WC.Data.Query.Dto.Dashboard;
using WC.Data.Query.Dto.Pagination;

namespace WC.Data.Query.IRepository
{
    public interface IDashboardQueryRepository
    {
        Task<(List<QrmgDashboardResponseDto>, PaginationInformationDto)> GetQrmgDashboardData(QrmgDashboardRequestDto request, CancellationToken ct);
        Task<(List<EngagementDashboardResponseDto>, PaginationInformationDto)> GetEngagementDashboardData(EngagementDashboardRequestDto request, CancellationToken ct);
        Task<(List<PillarLeaderDashboardResponseDto>, PaginationInformationDto)> GetPillarLeaderDashboardData(PillarLeaderDashboardRequestDto request, CancellationToken ct);
        Task<(List<ArchiveDashboardResponseDto>, PaginationInformationDto)> GetArchiveDashboardData(ArchiveDashboardRequestDto request, CancellationToken ct);
    }
}

