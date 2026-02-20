namespace WC.Integration.Query.Process
{
    public interface IAdminSharepointSync
    {
        Task<bool> GrantPermissionsAdmin(int roleId, string bu, string email, CancellationToken cancellationToken);
        Task<bool> RevokePermissionsAdmin(int roleId, string bu,  string email, CancellationToken cancellationToken);
        Task<bool> GrantPermissionsTeamAccess(string jobId, string bu, string email, CancellationToken cancellationToken);
        Task<bool> RevokePermissionsTeamAccess(string jobId, string bu, string email, CancellationToken cancellationToken);
        Task<bool> EnsureSupplementSectionAsync(string bu, string JobId);
        Task EnsureJobStructureAndPermissionsAsync(WC.Shared.DTO.Job.Job job, List<string> qrmgEmails, List<string> rnqpillarEmails);
    }
}
