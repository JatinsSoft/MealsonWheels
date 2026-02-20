namespace WC.Data.Command.Entities
{
    public partial class Role
    {
        public Role()
        {
            JobMembers = new HashSet<JobMember>();
            LeaderAssignments = new HashSet<LeaderAssignment>();
            SignOffs = new HashSet<SignOff>();
            UserRoles = new HashSet<UserRole>();
        }

        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public bool? IsActive { get; set; }
        public string RoleMoniker { get; set; } = null!;

        public virtual ICollection<JobMember> JobMembers { get; set; }
        public virtual ICollection<LeaderAssignment> LeaderAssignments { get; set; }
        public virtual ICollection<SignOff> SignOffs { get; set; }
        public virtual ICollection<UserRole> UserRoles { get; set; }
        public virtual ICollection<DeliverableInterimSectionSignOff> DeliverableInterimSectionSignOffs { get; set; }

    }
}
