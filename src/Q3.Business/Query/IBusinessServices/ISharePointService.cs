namespace WC.Business.Query.IBusinessServices
{
    public interface ISharePointService
    {
        Task<Stream?> DownloadFileAsync(string filePath);
    }
}
