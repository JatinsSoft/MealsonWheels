
namespace WC.Scheduler.Contstants
{
    public static class SchedulerConstants
    {
        public const string EmployeeSyncJobId = "daily-employee-sync";
        public const string JobSyncJobId = "daily-job-sync";
        public const string OnetimeBuMappingJobId = "onetime-bu-mapping-sync";
        public const string JobEmployeeTimesheetSyncJobId = "job-employee-timesheet-sync";
        public const string JobAccessSyncJobId = "daily-role-sync";
        public const string AutoArchiveStatusId = "daily-autoarchive-sync";
        public const string SendJobSyncFailureId = "daily-job-sync-failure";


        public const string EmployeeSyncCron = "0 0 * * *"; // Every midnight (12:00 AM)
        public const string JobSyncCron = "0 * * * *"; //Every Hour
        public const string JobEmployeeSyncCron = "0 */2 * * *"; //Every 2 Hour
        public const string JobAccessSyncCron = "0 0 * * *"; //Every Hour
        public const string AutoArchiveStatusCron = "0 0 * * *"; //Every Hour
        public const string JobSyncFailureCron = "0 0 * * *"; //Daily

    }
}
