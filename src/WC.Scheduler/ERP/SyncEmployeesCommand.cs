using MediatR;
using WC.Integration.ERP.Models.Request;

namespace WC.Scheduler.ERP
{
    public record SyncEmployeesCommand() : ERPLoginRequest, IRequest<bool>;
}