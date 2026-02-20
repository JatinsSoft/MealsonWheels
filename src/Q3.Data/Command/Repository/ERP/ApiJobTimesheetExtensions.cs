using WC.Data.Command.Dto;

namespace WC.Data.Command.Repository.ERP
{
    public static class ApiJobTimesheetExtensions
    {
        public static List<string> GetAllEmployeeIds(this JobEmployeeTimeSheetDto job)
        {
            return new[]
            {
                job.EP?.Select(x => x.EmployeeID),
                job.EL?.Select(x => x.EmployeeID),
                job.EQR?.Select(x => x.EmployeeID),
                job.ET?.Select(x => x.EmployeeID)
            }
            .Where(x => x != null)
            .SelectMany(x => x!)
            .Distinct()
            .ToList();
        }
    }
}
    


