using WC.Integration.ERP.Models.Response;

namespace WC.Scheduler.ERP.IBusinessServices
{
    public interface IErpJobRoleAccessService
    {
        Task<List<RoleSyncResponse>> JobRoleAccessChanges(CancellationToken cancellationToken = default);
    }
}
