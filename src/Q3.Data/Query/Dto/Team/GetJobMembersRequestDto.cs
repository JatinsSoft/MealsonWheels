

using WC.Shared.DTO.Pagination;

namespace WC.Data.DTO.Job
{
    public class GetJobMembersRequestDto : PaginationRequestDto
    {
        public int JobId { get; set; }

    }
}
