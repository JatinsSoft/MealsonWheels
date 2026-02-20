namespace WC.Shared.DTO.Pagination
{
    public class PaginationInformationDto
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public string? SortingColumn { get; set; }
        public string? SortingDirection { get; set; }
    }
}
