using MediatR;

using WC.Data.Command.Dto;

namespace WC.Scheduler.ERP
{
    public record SyncJobEmployeeTimeheetCommand() : IRequest<bool>
    {
        public List<JobEmployeeTimeSheetDto> TimeSheets { get; set; }
    }
}