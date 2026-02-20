using MediatR;

namespace WC.Scheduler.ERP
{
    public record SyncJobRoleAccessCommand() :  IRequest<bool>
    {

    }
}