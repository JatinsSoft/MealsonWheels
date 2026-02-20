namespace WC.Data.Query.Dto.Job
{
    public class GetCommentDto
    {
        public int CommentId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? ParentCommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsResolved { get; set; }
        public string CommentedBy { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public bool CanEditComment { get; set; }
        public bool CanEditReply { get; set; }
        public bool? IsEdited { get; set; }
    }
}
