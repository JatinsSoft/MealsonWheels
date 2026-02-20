namespace WC.Integration.ERP.Models.Response
{
    public class RoleSyncResponse
    {
        public string JobId { get; set; } = default!;
        public List<RoleTypesDto>? RoleTypes { get; set; }
    }
    public class RoleTypesDto
    {
        public string? RoleType { get; set; }
        public List<JobAccessRoleChangesDto>? Changes { get; set; }
    }
    public class JobAccessRoleChangesDto
    {
        public string? OldEmployeeID { get; set; }
        public string? NewEmployeeID { get; set; }
        public DateTime ChangeTimestamp { get; set; }
        public string? ChangedByUser { get; set; }
        public string? ChangeType { get; set; }
    }
}
