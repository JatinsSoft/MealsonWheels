using Microsoft.Extensions.Logging;

using WC.Integration.ERP.ERPInterfaces;
using WC.Integration.ERP.Models.Request;
using WC.Integration.ERP.Models.Response;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Shared.Config;

namespace WC.Scheduler.ERP.BusinessServices
{
    public class ErpJobRoleAccessService : IErpJobRoleAccessService
    {
        private readonly IErpRoleSyncApi _erpJobAccessSyncApi;
        private readonly WC.Shared.Config.ERP _erpOptions;
        private readonly ILogger<ErpJobRoleAccessService> _logger;
        public ErpJobRoleAccessService(IErpRoleSyncApi eRPJobAccessSync, ConfigurationOptions configurationOptions, ILogger<ErpJobRoleAccessService> logger)
        {
            _erpJobAccessSyncApi = eRPJobAccessSync;
            _erpOptions = configurationOptions.ERP;
            _logger = logger;
        }
        public async Task<List<RoleSyncResponse>> JobRoleAccessChanges(CancellationToken cancellationToken)
        {
            RoleSync response = new RoleSync();
            try
            {

                var days = new JobAccessChangeTrackRequest
                {
                    Days = _erpOptions.TdaysForAccessChange > 0 ? _erpOptions.TdaysForAccessChange : 3
                };
                response = await _erpJobAccessSyncApi.GetUpdatedRoleAsync(days, cancellationToken);
                _logger.LogInformation("Fetched {Count} job role access changes from ERP.", response.Data?.Count ?? 0);
            }
            catch (Exception xion)
            {
                _logger.LogError(xion, "Error occurred while fetching job role access changes from ERP.");
            }
            return response!.Data ?? new List<RoleSyncResponse>();          
        }
    }
}
