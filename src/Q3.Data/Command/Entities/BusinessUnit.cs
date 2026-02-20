namespace WC.Data.Command.Entities
{
    public partial class BusinessUnit
    {
        public BusinessUnit()
        {
            GuidanceContents = new HashSet<GuidanceContent>();
            Jobs = new HashSet<Job>();
            LeaderAssignments = new HashSet<LeaderAssignment>();
        }

        public int BusinessUnitId { get; set; }
        public string Name { get; set; } = null!;

        public virtual ICollection<GuidanceContent> GuidanceContents { get; set; }
        public virtual ICollection<Job> Jobs { get; set; }
        public virtual ICollection<LeaderAssignment> LeaderAssignments { get; set; }
    }
}
