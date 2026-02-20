namespace WC.Shared.DTO.Job
{

    public class CommentDto 
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? ParentCommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
 
    }
    
}

