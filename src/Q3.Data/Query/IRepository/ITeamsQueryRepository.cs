using WC.Data.DTO.Job;
using WC.Data.Query.Dto.Pagination;
using WC.Data.Query.Dto.Team;

namespace WC.Data.Query.IRepository
{
    public interface ITeamsQueryRepository
    {

        Task<List<TeamActionHistoryResponse>> GetActionHistory(int jobMemberId, CancellationToken cancellationToken);
        Task<GetJobMemberDetailsResponseDto?> GetJobMemberDetailsAsync(int jobMemberId, CancellationToken ct);
        Task<(List<JobMemberDto> MembersList, PaginationInformationDto Pagination)> GetJobMembersByJobIdAsync(GetJobMembersRequestDto membersRequestDto, CancellationToken cancellationToken);
    }
}
