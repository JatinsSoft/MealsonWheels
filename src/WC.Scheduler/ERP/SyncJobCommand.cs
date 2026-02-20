using MediatR;
using WC.Integration.ERP.Models.Response;

namespace WC.Scheduler.ERP
{
    public record SyncJobCommand() : IRequest<JobResponse>;
}