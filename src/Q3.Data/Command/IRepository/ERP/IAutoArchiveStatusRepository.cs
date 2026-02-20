
namespace WC.Data.Command.IRepository.ERP
{
    public interface IAutoArchiveStatusRepository
    {
        Task<(bool IsSuccess, string EmailBody)> AutoArchiveStatus(int archiveHours, string systemUser, CancellationToken cancellationToken);
    }
}
