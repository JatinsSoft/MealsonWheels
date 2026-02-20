namespace WC.Integration.ERP.Models.Response
{
    public class JobRoleAccessChanges
    {
        public string JobCode { get; set; } = default!;
        public string JobId { get; set; } = default!;
        public bool Found { get; set; }
        public RoleTypes[]? RoleTypes { get; set; }
        public string? Message { get; set; }
    }
    public class RoleTypes
    {
        public string? RoleType { get; set; }
        public JobAccessRoleChanges[]? Changes { get; set; }
    }
    public class JobAccessRoleChanges
    {
        public string? OldEmployeeID { get; set; }
        public string? NewEmployeeID { get; set; }
        public DateTime ChangeTimestamp { get; set; }
        public string? ChangedByUser { get; set; }
        public string? ChangeType { get; set; }
    }
}
