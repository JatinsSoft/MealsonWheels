
namespace WC.Data.Command.Entities
{
    public class AuditLog
    {
        public long AuditId { get; set; }                     // PK
        public int JobId { get; set; }                        // FK to Jobs
        public int? SectionId { get; set; }                   // FK to DocumentSections
        public int? DocumentId { get; set; }                  // FK to Documents
        public int ActionTypeId { get; set; }                 // FK to AuditActionType
        public int PerformedByUserId { get; set; }            // FK to Users
        public int UserRoleId { get; set; }                   // FK to Role
        public DateTime ActionTimeStamp { get; set; }
        public string? Remarks { get; set; }

        // Navigation properties
        public AuditActionType ActionType { get; set; } = null!;
        public User PerformedByUser { get; set; } = null!;
        public Role Role { get; set; } = null!;
        public Job Job { get; set; } = null!;
        public Document? Document { get; set; }
        public DocumentSection? Section { get; set; }
    }
}
