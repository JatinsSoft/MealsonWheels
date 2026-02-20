using System;
using System.Collections.Generic;

namespace WC.Data.Command.Entities
{
    public partial class DeliverableInterimSectionSignOff
    {
        public int SignOffId { get; set; }
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int DocumentId { get; set; }
        public int SignedBy { get; set; }
        public int RoleId { get; set; }
        public DateTime? SignedAt { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public virtual Job Job { get; set; } = null!;
        public virtual Document Document { get; set; } = null!;
        public virtual DocumentSection Section { get; set; } = null!;
        public virtual User SignedByUser { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;
    }
}
