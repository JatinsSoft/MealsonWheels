using Refit;
using WC.Integration.ERP.Models.Request;
using WC.Integration.ERP.Models.Response;

namespace WC.Integration.ERP.ERPInterfaces
{
    public interface IErpJobEmployeeTimeSheetApi
    {
        [Headers("Content-Type: application/json")]
        [Post("/viewdata/jobcost")]
        Task<TimeSheetResponse> GetJobEmployeeTimeSheet([Body] JobTimeSheetRequest request, CancellationToken cancellationToken);
    }
}
