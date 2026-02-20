
namespace WC.Data.Command.Dto
{
    public class EditCommentRequestDto
    {

        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int LoggedInUserId { get; set; }
        public List<EditCommentItemDto> Items { get; set; } = new();
    }

    public class EditCommentItemDto
    {
        public int CommentId { get; set; }
        public string CommentText { get; set; } = string.Empty;
    }
}



