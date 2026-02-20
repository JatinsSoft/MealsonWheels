namespace WC.Data.Command.Entities
{
    public partial class Dmsrepository
    {
        public int Dmsid { get; set; }
        public string? Dmsnumber { get; set; }
        public int JobId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ArchivedAt { get; set; }

        public virtual Job Job { get; set; } = null!;
    }
}
