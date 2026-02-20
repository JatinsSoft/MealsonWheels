using Microsoft.EntityFrameworkCore;

using WC.Data.Query.EFContext;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;
using WC.Data.Shared.Enums;

namespace WC.Data.Query.Repository
{
    public class ErpQueryRepository : IErpQueryRepository
    {
        private readonly WcEdmsQueriesContext _dbContext;

        public ErpQueryRepository(WcEdmsQueriesContext dbContext) 
        { 
            _dbContext = dbContext;
        }

        public async Task<List<string>> GetClosedJobs(int days, CancellationToken ct)
        {
            var sinceDate = DateTime.Now.AddDays(-days);
            var closedJobIds =  await _dbContext.JobStatusHistoryAuditLogs
                    .Where(x => x.Timestamp >= sinceDate)
                    .GroupBy(j => j.JobId)
                    .Where(g =>
                        g.Any(x => x.JobStatusId == (int)JobStatusEnums.Close) &&   // must contain status 2
                        !g.Any(x => x.JobStatusId == (int)JobStatusEnums.Archive)     // must NOT contain status 3
                    )
                    .Select(g => g.Key)
                    .ToListAsync(ct);

            return await _dbContext.Jobs
                .Where(x => closedJobIds.Contains(x.JobId) && x.ErpJobId != null)
                .Select(x => x.ErpJobId!)
                .ToListAsync(ct);
        }

        public async Task<Job?> GetJobStatus(string jobId, CancellationToken ct)
        {
            return await _dbContext.Jobs.FirstOrDefaultAsync(x => x.ErpJobId != null && x.ErpJobId.ToLower().Equals(jobId.ToLower()), ct);
        }
    }
}
