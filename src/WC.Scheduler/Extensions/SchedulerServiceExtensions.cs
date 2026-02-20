using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WC.Scheduler.Contstants;
using WC.Scheduler.ERP.Handlers;
using WC.Scheduler.JobHost;
using WC.Shared.Config;

namespace WC.Scheduler.Extensions
{
    public static class SchedulerServiceExtensions
    {
        public static IServiceCollection AddSchedulerJobs(this IServiceCollection services)
        {
            services.AddScoped<EmployeeSyncJob>();
            services.AddScoped<JobSyncJob>();
            services.AddScoped<MapBusinessUnitSingleton>();
            services.AddScoped<JobEmployeeTimeSheet>();
            services.AddScoped<RoleSyncJob>();
            services.AddScoped<AutoArchiveJob>();
            services.AddScoped<JobSyncFailure>();
            services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(SyncJobCommandHandler).Assembly));

            return services;
        }

        public static void ConfigureRecurringJobs(this IServiceProvider serviceProvider)
        {
            var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
            var logger = loggerFactory.CreateLogger("SchedulerServiceExtensions");

            try
            {
                logger.LogInformation("Fetching instance of IRecurringJobManager inside SchedulerServiceExtensions");
                var jobManager = serviceProvider.GetRequiredService<IRecurringJobManager>();

                logger.LogInformation("Fetching instance of IBackgroundJobClient inside SchedulerServiceExtensions");
                var backgroundJobs = serviceProvider.GetRequiredService<IBackgroundJobClient>();

                logger.LogInformation("Fetching instance of IOptions<SchedulerSettings> inside SchedulerServiceExtensions");
                var settings = serviceProvider.GetRequiredService<IOptions<SchedulerSettings>>().Value;


                logger.LogInformation("Fetching timezone");
                var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");

                logger.LogInformation("Checking flags for recurring and background jobs");
                // Employee Sync
                if (settings.EmployeeSyncCron)
                {
                    logger.LogInformation("Running EmployeeSyncCron job");

                    jobManager.AddOrUpdate<EmployeeSyncJob>(
                        SchedulerConstants.EmployeeSyncJobId,
                        job => job.ExecuteAsync(CancellationToken.None),
                        SchedulerConstants.EmployeeSyncCron,
                        new RecurringJobOptions { TimeZone = indiaTimeZone });
                }
                else
                {
                    logger.LogInformation("Removing EmployeeSyncCron job");
                    jobManager.RemoveIfExists(SchedulerConstants.EmployeeSyncJobId);
                }

                // Job Sync
                if (settings.JobSyncCron)
                {
                    logger.LogInformation("Running JobSyncCron job");
                    jobManager.AddOrUpdate<JobSyncJob>(
                        SchedulerConstants.JobSyncJobId,
                        job => job.ExecuteAsync(CancellationToken.None),
                        SchedulerConstants.JobSyncCron,
                        new RecurringJobOptions { TimeZone = indiaTimeZone });
                }
                else
                {
                    logger.LogInformation("Removing JobSyncCron job");
                    jobManager.RemoveIfExists(SchedulerConstants.JobSyncJobId);
                }

                // One-time BU Mapping
                if (settings.RunOneTimeBuMappingJob)
                {
                    logger.LogInformation("Running BU mapping job");

                    try
                    {
                        backgroundJobs.Enqueue<MapBusinessUnitSingleton>(
                        job => job.ExecuteAsync(CancellationToken.None));
                    }
                    catch (Exception e)
                    {
                        logger.LogError("Error while running BU mapping job:" + e.Message);
                    }
                }

                // TimeSheet Sync
                if (settings.JobEmployeeSyncCron)
                {
                    logger.LogInformation("Running JobEmployeeSyncCron job");
                    jobManager.AddOrUpdate<JobEmployeeTimeSheet>(
                        SchedulerConstants.JobEmployeeTimesheetSyncJobId,
                        job => job.ExecuteAsync(CancellationToken.None),
                        SchedulerConstants.JobEmployeeSyncCron,
                        new RecurringJobOptions { TimeZone = indiaTimeZone });
                }
                else
                {
                    logger.LogInformation("Removing JobEmployeeSyncCron job");
                    jobManager.RemoveIfExists(SchedulerConstants.JobEmployeeTimesheetSyncJobId);
                }

                // Role Sync
                if (settings.JobAccessSyncCron)
                {
                    logger.LogInformation("Running JobAccessSyncCron job");
                    jobManager.AddOrUpdate<RoleSyncJob>(
                        SchedulerConstants.JobAccessSyncJobId,
                        job => job.ExecuteAsync(CancellationToken.None),
                        SchedulerConstants.JobAccessSyncCron,
                        new RecurringJobOptions { TimeZone = indiaTimeZone });
                }
                else
                {
                    logger.LogInformation("Removing JobAccessSyncCron job");
                    jobManager.RemoveIfExists(SchedulerConstants.JobAccessSyncJobId);
                }

                // Auto Archive
                if (settings.AutoArchiveStatusCron)
                {
                    logger.LogInformation("Running AutoArchiveStatusCron job");
                    jobManager.AddOrUpdate<AutoArchiveJob>(
                        SchedulerConstants.AutoArchiveStatusId,
                        job => job.ExecuteAsync(CancellationToken.None),
                        SchedulerConstants.AutoArchiveStatusCron,
                        new RecurringJobOptions { TimeZone = indiaTimeZone });
                }
                else
                {
                    logger.LogInformation("Removing AutoArchiveStatusCron job");
                    jobManager.RemoveIfExists(SchedulerConstants.AutoArchiveStatusId);
                }

                // Auto Archive
                if (settings.JobSyncFailureNotificationCron)
                {
                    logger.LogInformation("Running JobSyncFailureNotificationCron job");
                    jobManager.AddOrUpdate<JobSyncFailure>(
                        SchedulerConstants.SendJobSyncFailureId,
                        job => job.ExecuteAsync(CancellationToken.None),
                        SchedulerConstants.JobSyncFailureCron,
                        new RecurringJobOptions { TimeZone = indiaTimeZone });
                }
                else
                {
                    logger.LogInformation("Removing JobSyncFailureNotificationCron job");
                    jobManager.RemoveIfExists(SchedulerConstants.SendJobSyncFailureId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in ConfigureRecurringJobs");
            }

        }

    }
}
