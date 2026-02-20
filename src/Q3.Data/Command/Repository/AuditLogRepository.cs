using Microsoft.EntityFrameworkCore;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using static WC.Data.Shared.Constants.AppConstants;

namespace WC.Data.Command.Repository
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly WcEdmsCommandContext _context;
        public AuditLogRepository(WcEdmsCommandContext context)
        {
            _context = context;
        }
      
        public async Task<bool> SaveAuditLogDocumentAsync(AuditLog auditLog, CancellationToken cancellationToken)
        {
            var audit = new AuditLog
            {
                JobId = auditLog.JobId,
                SectionId = auditLog.SectionId,
                DocumentId = auditLog.DocumentId,
                ActionTypeId = auditLog.ActionTypeId,
                PerformedByUserId = auditLog.PerformedByUserId,
                UserRoleId = auditLog.UserRoleId,
                ActionTimeStamp = DateTime.Now,
                Remarks = auditLog.Remarks
            };

            _context.AuditLogs.Add(audit);
            var res = await _context.SaveChangesAsync(cancellationToken);
            return res > NumberConstants.Zero;
        }

        public async Task<bool> SaveAuditLogTeamAsync(TeamAccessAuditLog teamAccessAuditLog, CancellationToken cancellationToken)
        {
            _context.TeamAccessAuditLogs.Add(teamAccessAuditLog);
           
            var res = await _context.SaveChangesAsync(cancellationToken);
            
            return res > NumberConstants.Zero;
        }

        public async Task<bool> SaveAdminAuditLogGuidanceContentAsync(AdminAuditLogGuidanceContent adminAuditLogGuidanceContent, CancellationToken cancellationToken)
        {
            var audit = new AdminAuditLogGuidanceContent
            {
                BusinessUnitId = adminAuditLogGuidanceContent.BusinessUnitId,
                SectionId = adminAuditLogGuidanceContent.SectionId,
                OldDescription = adminAuditLogGuidanceContent.OldDescription,
                NewDescription = adminAuditLogGuidanceContent.NewDescription,
                CreatedAt = adminAuditLogGuidanceContent.CreatedAt,
                CreatedBy = adminAuditLogGuidanceContent.CreatedBy,
                ModifiedAt = adminAuditLogGuidanceContent.ModifiedAt,
                ModifiedBy = adminAuditLogGuidanceContent.ModifiedBy
            };

           
                _context.AdminAuditLogGuidanceContents.Add(audit);
                var res = await _context.SaveChangesAsync(cancellationToken);
           
            return res > NumberConstants.Zero;
        }

        public async Task<bool> SaveAdminAuditLogUsersAsync(AdminAuditLogUser adminAuditLogUser, CancellationToken cancellationToken)
        {
            var audit = new AdminAuditLogUser
            {
               
                MemberUserId = adminAuditLogUser.MemberUserId,
                BusinessUnitId = adminAuditLogUser.BusinessUnitId,
                ActionTypeId = adminAuditLogUser.ActionTypeId,
                PerformedByUserId = adminAuditLogUser.PerformedByUserId,
                MemberRoleId = adminAuditLogUser.MemberRoleId,
                Remarks = adminAuditLogUser.Remarks,
                CreatedAt = adminAuditLogUser.CreatedAt,
                CreatedBy = adminAuditLogUser.PerformedByUserId,
                ModifiedAt = adminAuditLogUser.ModifiedAt,
                ModifiedBy = adminAuditLogUser.PerformedByUserId,
            };
            _context.AdminAuditLogUsers.Add(audit);
            var res = await _context.SaveChangesAsync(cancellationToken);
            return res > NumberConstants.Zero;
        }

        public async Task<bool> AddReopenRequestAuditLogAsync(ArchivedJobReopenRequestAuditLog log, CancellationToken ct)
        {
            await _context.ArchivedJobReopenRequestAuditLogs.AddAsync(log, ct);
            return await _context.SaveChangesAsync(ct) > 0;
        }
        public async Task AddJobStatusAuditLogOnReopenAsync(int jobId, int rnqUserId, CancellationToken ct)
        {
            var archivedLog = await _context.ArchivedJobReopenRequestAuditLogs
                .Where(x => x.JobId == jobId)
                .OrderByDescending(x => x.Timestamp)
                .FirstOrDefaultAsync(ct);

            if (archivedLog == null)
                throw new InvalidOperationException($"Archived audit not found for Job {jobId}");

            var newLog = new JobStatusHistoryAuditLog
            {
                JobId = jobId,
                JobStatusId = (int)JobStatusEnums.Archive,
                PerformedByUserId = archivedLog.PerformedByUserId,
                RoleId = archivedLog.RoleId,
                ReopenedApprovalBy = rnqUserId,
                Remark = $"Job status changed to Open on {DateTime.Now}",
                Timestamp = DateTime.Now
            };

            _context.JobStatusHistoryAuditLogs.Add(newLog);
            await _context.SaveChangesAsync(ct);

        }

        public async Task<bool> AddJobStatusHistoryAuditLogAsync(JobStatusHistoryAuditLog log, CancellationToken ct)
        {
            await _context.JobStatusHistoryAuditLogs.AddAsync(log, ct);
            return await _context.SaveChangesAsync(ct) > 0;
        }
    }
}
