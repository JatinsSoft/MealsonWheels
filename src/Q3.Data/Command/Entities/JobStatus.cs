namespace WC.Data.Command.Entities
{
    public partial class JobStatus
    {
        public JobStatus()
        {
            Jobs = new HashSet<Job>();
        }

        public int JobStatusId { get; set; }
        public string JobStatusName { get; set; } = null!;
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }

        public virtual ICollection<Job> Jobs { get; set; }
    }
}
