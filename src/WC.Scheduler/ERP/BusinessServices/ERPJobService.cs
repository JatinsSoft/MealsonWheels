using Microsoft.Extensions.Logging;

using WC.Integration.ERP.ERPInterfaces;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Shared.Config;
using WC.Shared.DTO.Job;

namespace WC.Scheduler.ERP.BusinessServices
{
    public class ErpJobService : IErpJobService
    {
        private readonly IErpJobSyncApi _jobSyncApi;
        private readonly WC.Shared.Config.ERP _erpOptions;
        private readonly ILogger<ErpJobService> _logger;
        public ErpJobService(IErpJobSyncApi jobSyncApi, ConfigurationOptions configurationOptions, ILogger<ErpJobService> logger)
        {
            _jobSyncApi = jobSyncApi;
            _erpOptions = configurationOptions.ERP;
            _logger = logger;

        }

        public async Task<List<Job>> GetJobsAsync(CancellationToken cancellationToken)
        {
            WC.Integration.ERP.Models.Response.JobResponse response = new Integration.ERP.Models.Response.JobResponse();
            var days = _erpOptions.Tdays > 0 ? _erpOptions.Tdays : 3;

            try
            {
                response = await _jobSyncApi.GetJobsAsync(cancellationToken, days);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching jobs from ERP.");
            }

            var jobList = response.Data;

            _logger.LogInformation("Fetched {Count} jobs from ERP.", jobList?.Count ?? 0);
            _logger.LogInformation("Job data: {@JobList}", jobList);

            return response.Data.Select(x => new Job
            {
                JobId = x.JobId,
                JobCode = x.JobCode,
                JobName = x.JobName,
                ClientName = x.ClientName,
                Solution = x.Solution,
                JobCodeStatus = x.JobCodeStatus,
                Offering = x.Offering,
                BudgetedHours = x.BudgetedHours,
                ActualHours = x.ActualHours,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                EnquiryNumber = x.EnquiryNumber,
                JobFee = x.JobFee,
                El= x.El,
                Ep= x.Ep,
                Eqr= x.Eqr,
                Bu= x.Bu
            }).ToList();
        }
    }
}
