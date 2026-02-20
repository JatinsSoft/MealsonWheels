
namespace WC.Shared.Config
{
    public class SchedulerSettings
    {
        public bool RunOneTimeBuMappingJob { get; set; }
        public bool EmployeeSyncCron { get; set; }
        public bool JobSyncCron { get; set; }
        public bool JobEmployeeSyncCron { get; set; }
        public bool JobAccessSyncCron { get; set; }
        public bool AutoArchiveStatusCron { get; set; }
        public bool JobSyncFailureNotificationCron { get; set; }

    }
}
