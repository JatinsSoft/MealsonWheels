
using WC.Data.Command.Dto;

namespace WC.Data.Command.IRepository.ERP
{
    public interface IJobSyncFailureNotificationRepository
    {
        Task<JobSyncFailureDto> JobSyncFailureNotification(int actionDmsDays, CancellationToken cancellationToken);
    }
}