using MediatR;

namespace WC.Scheduler.ERP
{
    public record SyncAutoArchiveCommand() : IRequest<bool> { }
}
