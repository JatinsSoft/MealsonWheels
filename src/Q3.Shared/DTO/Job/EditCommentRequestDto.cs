
namespace WC.Shared.DTO.Job
{
    public class EditCommentsRequestDto
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public List<EditCommentItemDto> Items { get; set; } = new();
    }

    public class EditCommentItemDto
    {
        public int CommentId { get; set; }          
        public string CommentText { get; set; } = string.Empty;
    }
}

