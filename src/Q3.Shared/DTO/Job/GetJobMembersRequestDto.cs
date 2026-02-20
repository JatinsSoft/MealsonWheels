using WC.Shared.DTO.Pagination;

namespace WC.Shared.DTO.Job
{
    public class GetJobMembersRequestDto : PaginationInformationDto
    {
        public int JobMemberId { get; set; }
    }
}
