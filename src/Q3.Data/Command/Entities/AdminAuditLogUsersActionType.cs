using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WC.Data.Command.Entities
{
    public partial class AdminAuditLogUsersActionType
    {
        public int ActionTypeId { get; set; }
        public string Action { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public string? Description { get; set; }

        // Navigation property
        public virtual ICollection<AdminAuditLogUser> AdminAuditLogUsers { get; set; } = new HashSet<AdminAuditLogUser>();
    }

}
