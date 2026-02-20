using Refit;

using WC.Integration.ERP.Models.Request;
using WC.Integration.ERP.Models.Response;

namespace WC.Integration.ERP.ERPInterfaces
{
    public interface IErpRoleSyncApi
    {
        [Headers("Content-Type: application/json")]
        [Post("/ViewData/JobAccessChangeTrack")]
        Task<RoleSync> GetUpdatedRoleAsync([Body] JobAccessChangeTrackRequest request, CancellationToken cancellationToken);
    }
}
