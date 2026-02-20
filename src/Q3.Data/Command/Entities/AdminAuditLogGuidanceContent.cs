
using WC.Data.Command.Entities.Abstractions;

namespace WC.Data.Command.Entities
{
    public class AdminAuditLogGuidanceContent : BaseEntity
    {
        public int AuditLogId { get; set; }
        public int? BusinessUnitId { get; set; }
        public int? SectionId { get; set; }
        public string? OldDescription { get; set; }
        public string? NewDescription { get; set; }
        
        // Navigation properties
        public virtual BusinessUnit? BusinessUnit { get; set; }
        public virtual DocumentSection? Section { get; set; }
        
    }
}
