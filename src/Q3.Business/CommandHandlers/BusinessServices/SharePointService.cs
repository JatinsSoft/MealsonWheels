using Microsoft.Extensions.Logging;

using WC.Business.CommandHandlers.IBusinessServices;
using WC.Integration.Command.Sharepoint;

namespace WC.Business.CommandHandlers.BusinessServices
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

        public async Task<bool> UploadFileAsync(string folderPath, string fileName, Stream fileStream)
        {
            using var content = new StreamContent(fileStream);
            var response = await _sharePointApi.UploadFileAsync(folderPath, fileName, content);
            try
            {
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Upload file failed: {Content}", ex.Message);
                return false;
            }
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            var response = await _sharePointApi.DeleteFileAsync(filePath);
            try
            {
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex) 
            {
                _logger.LogError("Delete file failed: {Content}", ex.Message);
                return false;
            }
        }
    }
}
