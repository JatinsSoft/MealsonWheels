using MediatR;
using WC.Data.Query.Entities;

namespace WC.Scheduler.ERP
{
    public record GetAllJobsQuery : IRequest<List<Job>>
    {
    }
}
