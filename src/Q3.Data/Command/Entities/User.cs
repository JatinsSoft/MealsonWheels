namespace WC.Data.Command.Entities
{
    public partial class User
    {
        public User()
        {
            Comments = new HashSet<Comment>();
            DocumentDeletedByNavigations = new HashSet<Document>();
            DocumentUploadedByNavigations = new HashSet<Document>();
            GuidanceContentCreatedByNavigations = new HashSet<GuidanceContent>();
            GuidanceContentUpdatedByNavigations = new HashSet<GuidanceContent>();
            JobMembers = new HashSet<JobMember>();
            LeaderAssignmentAssignedByNavigations = new HashSet<LeaderAssignment>();
            LeaderAssignmentUsers = new HashSet<LeaderAssignment>();
            Notifications = new HashSet<Notification>();
            SignOffs = new HashSet<SignOff>();
            UserRoleCreatedByNavigations = new HashSet<UserRole>();
            UserRoleUpdatedByNavigations = new HashSet<UserRole>();
            UserRoleUsers = new HashSet<UserRole>();
        }

        public int UserId { get; set; }
        public string EmployeeId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime ModifiedOn { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public string Name { get; set; } = null!;
        public string? Tier { get; set; }
        public string? Entity { get; set; }
        public string? Location { get; set; }
        public string? Competency { get; set; }
        public string? SuperCoach { get; set; }
        public string? CoSuperCoach { get; set; }
        public DateTime? DOJ { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Designation { get; set; }
        public string? BusinessUnit { get; set; }

        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Document> DocumentDeletedByNavigations { get; set; }
        public virtual ICollection<Document> DocumentUploadedByNavigations { get; set; }
        public virtual ICollection<GuidanceContent> GuidanceContentCreatedByNavigations { get; set; }
        public virtual ICollection<GuidanceContent> GuidanceContentUpdatedByNavigations { get; set; }
        public virtual ICollection<JobMember> JobMembers { get; set; }
        public virtual ICollection<LeaderAssignment> LeaderAssignmentAssignedByNavigations { get; set; }
        public virtual ICollection<LeaderAssignment> LeaderAssignmentUsers { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
        public virtual ICollection<SignOff> SignOffs { get; set; }
        public virtual ICollection<UserRole> UserRoleCreatedByNavigations { get; set; }
        public virtual ICollection<UserRole> UserRoleUpdatedByNavigations { get; set; }
        public virtual ICollection<UserRole> UserRoleUsers { get; set; }
        public virtual ICollection<DeliverableInterimSectionSignOff> DeliverableInterimSectionSignOffs { get; set; }

    }
}
