
namespace WC.Data.Command.Entities
{
    public partial class JobReopenActionTypes
    {
        public JobReopenActionTypes()
        {
            JobReopenRequests = new HashSet<JobReopenRequest>();
        }

        public short JobReopenActionTypeId { get; set; }
        public string ActionName { get; set; } = null!;

        // Navigation Property
        public virtual ICollection<JobReopenRequest> JobReopenRequests { get; set; } = new HashSet<JobReopenRequest>();
    }
}
