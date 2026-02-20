using Refit;
using WC.Integration.ERP.Models.Response;

namespace WC.Integration.ERP.ERPInterfaces
{
    public interface IErpEmployeSyncApi
    {
        [Get("/ViewData/GetEmployees")]
        Task<EmployeeResponse> GetUsersAsync(CancellationToken cancellationToken = default);
    }
    
}
