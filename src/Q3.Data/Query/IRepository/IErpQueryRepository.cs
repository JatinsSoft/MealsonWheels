using WC.Data.Query.Entities;

namespace WC.Data.Query.IRepository
{
    public interface IErpQueryRepository
    {
        Task<List<string>> GetClosedJobs(int days, CancellationToken ct);
        Task<Job?> GetJobStatus(string jobId, CancellationToken ct);
    }
}
