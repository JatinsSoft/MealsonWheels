namespace WC.Data.Command.Entities
{
    public partial class Comment
    {
        public Comment()
        {
            InverseParentComment = new HashSet<Comment>();
        }

        public int CommentId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? ParentCommentId { get; set; }
        public string? CommentText { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? IsResolved { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsEdited { get; set; } = false;
        public DateTime? UpdatedAt { get; set; }
        public virtual User CreatedByNavigation { get; set; } = null!;
        public virtual Job Job { get; set; } = null!;
        public virtual Comment? ParentComment { get; set; }
        public virtual DocumentSection Section { get; set; } = null!;
        public virtual ICollection<Comment> InverseParentComment { get; set; }
    }
}
