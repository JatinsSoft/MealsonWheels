using WC.Data.Command.Entities;

namespace WC.Data.Command.IRepository
{
    public interface IAuditLogRepository
    {
        Task<bool> SaveAuditLogDocumentAsync(AuditLog auditLog, CancellationToken cancellationToken);
        Task<bool> SaveAuditLogTeamAsync(TeamAccessAuditLog teamAccessAuditLog, CancellationToken cancellationToken);
        Task<bool> SaveAdminAuditLogGuidanceContentAsync(AdminAuditLogGuidanceContent adminAuditLogGuidanceContent, CancellationToken cancellationToken);
        Task<bool> SaveAdminAuditLogUsersAsync(AdminAuditLogUser adminAuditLogUser, CancellationToken cancellationToken);
        Task<bool> AddReopenRequestAuditLogAsync(ArchivedJobReopenRequestAuditLog log, CancellationToken ct);
        Task<bool> AddJobStatusHistoryAuditLogAsync(JobStatusHistoryAuditLog log, CancellationToken ct);
        Task AddJobStatusAuditLogOnReopenAsync(int jobId, int rnqUserId, CancellationToken ct);
    }
}
