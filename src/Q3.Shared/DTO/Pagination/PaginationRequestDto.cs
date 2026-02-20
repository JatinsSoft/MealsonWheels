namespace WC.Shared.DTO.Pagination
{
    public class PaginationRequestDto
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SortingColumn { get; set; }
        public string SortingDirection { get; set; }

    }
}
