using WC.Data.Command.Entities;

namespace WC.Data.Command.Repository
{
    public class Dmsrepositories : Dmsrepository
    {
        public string DMSNumber { get; set; }
        public int DMSId { get; set; }
        public int JobID { get; set; }
        public DateTime CreatedAt { get; set; }
        public object ArchivedAt { get; set; }
    }
}