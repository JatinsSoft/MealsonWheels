using WC.Data.Command.Entities;
namespace WC.Data.Command.IRepository.ERP
{
    public interface IEmployeeSyncRepository
    {
        Task<(bool IsResult, string EmailBody)> SynchronizeEmployeeAsync(List<User> ERPEmployees, CancellationToken cancellationToken = default);
    }
}
