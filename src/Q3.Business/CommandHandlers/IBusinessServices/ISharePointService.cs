namespace WC.Business.CommandHandlers.IBusinessServices
{
    public interface ISharePointService
    {
        Task<bool> UploadFileAsync(string folderPath, string fileName, Stream fileStream);
        Task<bool> DeleteFileAsync(string filePath);
    }
}
