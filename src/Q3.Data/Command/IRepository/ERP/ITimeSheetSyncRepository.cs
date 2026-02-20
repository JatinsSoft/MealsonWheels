using WC.Data.Command.Dto;
using WC.Data.Command.Entities;

namespace WC.Data.Command.IRepository.ERP
{
    public interface ITimeSheetSyncRepository
    {
        Task<(bool TimeSheetResponse, string EmailBody)> UpsertJobEmployeeTimeSheetAsync(List<JobEmployeeTimeSheetDto> timesheet, CancellationToken cancellationToken);
    }

}
