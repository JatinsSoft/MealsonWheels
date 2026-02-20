using System.Threading.Tasks;

using WC.Data.Command.Dto;

namespace WC.Data.Command.IRepository.ERP
{
    public interface IJobRoleAccessSyncRespository
    {
        Task<(List<SharepointRoleChange>, string EmailBody)> SynchronizeJobRoleAccessAsync(List<RoleUpdateDto> jobRoleAccess, string systemUser, CancellationToken cancellationToken);
    }

}
