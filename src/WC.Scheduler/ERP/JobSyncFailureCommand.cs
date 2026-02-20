using MediatR;

namespace WC.Scheduler.ERP
{
    public record JobSyncFailureCommand() : IRequest<bool> { }
}