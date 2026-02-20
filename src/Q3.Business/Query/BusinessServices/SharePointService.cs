using Microsoft.Extensions.Logging;

using WC.Business.Query.IBusinessServices;
using WC.Integration.Query.Sharepoint;

namespace WC.Business.Query.BusinessServices
{
    public class SharePointService : ISharePointService
    {
        private readonly ILogger<SharePointService> _logger;
        private readonly ISharePointApi _sharePointApi;

        public SharePointService(ILogger<SharePointService> logger, ISharePointApi sharePointApi)
        {
            _logger = logger;
            _sharePointApi = sharePointApi;
        }

        public async Task<Stream?> DownloadFileAsync(string filePath)
        {
            var response = await _sharePointApi.DownloadFileAsync(filePath);
            try
            {
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStreamAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Download failed for file {filePath} with message: {ex.Message}");
                return null;
            }
        }
    }
}
