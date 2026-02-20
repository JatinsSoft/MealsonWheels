

using Microsoft.Extensions.Logging;

using WC.Integration.ERP.ERPInterfaces;
using WC.Integration.ERP.Models.Request;
using WC.Integration.ERP.Models.Response;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Shared.DTO.Job;

namespace WC.Scheduler.ERP.BusinessServices
{
    public class ErpJobEmployeeTimesheetService : IErpJobEmployeeTimesheetService
    {
        private readonly IErpJobEmployeeTimeSheetApi _erpJobEmployeeTimeSheetApi;
        private readonly ILogger<ErpJobEmployeeTimesheetService> _logger;
        public ErpJobEmployeeTimesheetService(IErpJobEmployeeTimeSheetApi erpJobEmployeeTimeSheetApi, ILogger<ErpJobEmployeeTimesheetService> logger)
        {
            _erpJobEmployeeTimeSheetApi = erpJobEmployeeTimeSheetApi;
            _logger = logger;
        }

        public async Task<List<TimeSheet>> GetJobEmployeeTimesheetAsync(List<string> jobCodes, CancellationToken cancellationToken)
        {
            if (jobCodes == null || jobCodes.Count == 0)
            {
                _logger.LogWarning("GetJobEmployeeTimesheetAsync called with empty jobCodes list.");
                return new List<TimeSheet>();
            }

            try
            {
                var jobscodesRequest = new JobTimeSheetRequest
                {
                    JobIDs = jobCodes
                };
                var response = await _erpJobEmployeeTimeSheetApi.GetJobEmployeeTimeSheet(jobscodesRequest, cancellationToken);

                if (response == null)
                {
                    _logger.LogError("ERP API returned null response for jobCodes: {JobCodes}", jobCodes);
                    return new List<TimeSheet>();
                }

                if (!response.Success)
                {
                    _logger.LogWarning("ERP API returned unsuccessful status: {Message}", response.Message);
                }

                return response.Data ?? new List<TimeSheet>();
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("GetJobEmployeeTimesheetAsync operation was canceled.");
                return new List<TimeSheet>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calling ERP -> GetJobEmployeeTimeSheet API.");
                return new List<TimeSheet>();
            }
        }

    }
}
