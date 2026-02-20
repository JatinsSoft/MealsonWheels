using WC.Integration.ERP.Models.Response;
using WC.Shared.DTO.Job;

namespace WC.Scheduler.ERP.IBusinessServices
{
    public interface IErpJobEmployeeTimesheetService
    {
        Task<List<TimeSheet>> GetJobEmployeeTimesheetAsync(List<string> jobCodes, CancellationToken cancellationToken);
    }
}
