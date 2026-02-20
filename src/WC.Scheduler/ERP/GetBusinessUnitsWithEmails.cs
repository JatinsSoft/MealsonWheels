using MediatR;

namespace WC.Scheduler.ERP
{
    public record GetBusinessUnitsWithEmails : IRequest<bool>;
}
