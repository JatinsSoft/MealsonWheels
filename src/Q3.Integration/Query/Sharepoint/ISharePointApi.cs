using Refit;

namespace WC.Integration.Query.Sharepoint
{
    public interface ISharePointApi
    {
        [Get("/_api/web/GetFileByServerRelativeUrl('{fileUrl}')/$value")]
        Task<HttpResponseMessage> DownloadFileAsync([AliasAs("fileUrl")] string fileUrl);
    }
}
