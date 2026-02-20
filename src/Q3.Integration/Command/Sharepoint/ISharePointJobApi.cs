using Refit;
using WC.Integration.DTO;

namespace WC.Integration.Command.Sharepoint
{
    public interface ISharePointJobApi
    {
        // Create a folder
        [Post("/_api/web/folders")]
        Task<HttpResponseMessage> CreateFolder([Body] CreateFolderPayload payload);

        // Break inheritance on folder's list item
        [Post("/_api/web/GetFolderByServerRelativeUrl('{serverRelativeUrl}')/ListItemAllFields/breakroleinheritance(copyRoleAssignments=true,clearSubscopes=true)")]
        Task<HttpResponseMessage> BreakRoleInheritance([AliasAs("serverRelativeUrl")] string serverRelativeUrl);

        // Ensure user exists on site
        [Post("/_api/web/ensureuser")]
        Task<ApiResponse<EnsureUserResponse>> EnsureUser([Body] object payload);

        // Add role assignment
        [Post("/_api/web/GetFolderByServerRelativeUrl('{serverRelativeUrl}')/ListItemAllFields/roleassignments/addroleassignment(principalid={principalId},roledefid={roleDefId})")]
        Task<HttpResponseMessage> AddRoleAssignment(string serverRelativeUrl, int principalId, int roleDefId);

        // Remove role assignment
        [Post("/_api/web/GetFolderByServerRelativeUrl('{serverRelativeUrl}')/ListItemAllFields/roleassignments/removeroleassignment(principalid={principalId})")]
        Task<HttpResponseMessage> RemoveRoleAssignment([AliasAs("serverRelativeUrl")] string serverRelativeUrl, [AliasAs("principalId")] int principalId);
    }
}
