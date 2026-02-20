
namespace WC.Scheduler.Orchestrator.TimeSheet
{
    public interface IJobTimeSheetSchedular
    {
        Task TimeSheetDailySyncAsync(CancellationToken cancellationToken);
    }
}
