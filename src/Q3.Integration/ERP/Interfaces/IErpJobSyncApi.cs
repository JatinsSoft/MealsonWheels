using Refit;
using WC.Integration.ERP.Models.Response;

namespace WC.Integration.ERP.ERPInterfaces
{
    public interface IErpJobSyncApi
    {
        [Get("/viewdata/getJobLists")]
        Task<JobResponse> GetJobsAsync(CancellationToken cancellationToken, [AliasAs("t_days")] int days = 3);
    }
}
