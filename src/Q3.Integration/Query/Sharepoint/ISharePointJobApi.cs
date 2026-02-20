using Refit;

namespace WC.Integration.Query.Sharepoint
{
    public interface ISharePointJobApi
    {
        [Get("/_api/web/GetFolderByServerRelativeUrl('{folderPath}')")]
        Task<ApiResponse<HttpResponseMessage>> GetFolder([AliasAs("folderPath")] string folderPath);

    }
}
