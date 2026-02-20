using Refit;

namespace WC.Integration.Command.Sharepoint
{
    public interface ISharePointApi
    {
        // Create folder
        [Post("/_api/web/folders")]
        Task<HttpResponseMessage> CreateFolderAsync([Body] object folder);

        // Upload file
        [Post("/_api/web/GetFolderByServerRelativeUrl('{folderPath}')/Files/add(url='{fileName}',overwrite=true)")]
        Task<HttpResponseMessage> UploadFileAsync([AliasAs("folderPath")] string folderPath, [AliasAs("fileName")] string fileName, [Body] HttpContent content);

        // Delete file
        [Post("/_api/web/GetFileByServerRelativeUrl('{fileUrl}')/recycle()")]
        Task<HttpResponseMessage> DeleteFileAsync([AliasAs("fileUrl")] string fileUrl);
    }
}
