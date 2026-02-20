using WC.Data.Command.Entities;

namespace WC.Scheduler.ERP.IBusinessServices
{
    public interface IErpEmployeeService
    {
        Task<List<User>> GetUsersAsync(CancellationToken cancellationToken);
    }
}
