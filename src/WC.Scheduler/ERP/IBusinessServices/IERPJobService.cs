using WC.Shared.DTO.Job;

namespace WC.Scheduler.ERP.IBusinessServices
{
    public interface IErpJobService
    {
        Task<List<Job>> GetJobsAsync(CancellationToken cancellationToken);
    }
}
