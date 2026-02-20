using AutoMapper;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using WC.Data.Command.Dto;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Query.IRepository;
using WC.Integration.DTO;
using WC.Integration.ERP.ERPInterfaces;
using WC.Integration.ERP.Models.Request;
using WC.Integration.IServices;
using WC.Shared.Config;

namespace WC.Scheduler.Orchestrator.TimeSheet
{
    public class JobTimesheetScheduler : IJobTimeSheetSchedular
    {
        private readonly ILogger<JobTimesheetScheduler> _logger;
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IErpJobEmployeeTimeSheetApi _erpApi;
        private readonly ITimeSheetSyncRepository _timeSheetRepository;
        private readonly IMapper _mapper;
        private readonly IEmailNotificationService _emailService;
        private readonly ConfigurationOptions _settings;

        public JobTimesheetScheduler(
            ILogger<JobTimesheetScheduler> logger,
            IJobQueryRepository jobQueryRepository,
            IErpJobEmployeeTimeSheetApi erpApi,
            ITimeSheetSyncRepository timeSheetRepository,
            IMapper mapper,
            IEmailNotificationService emailService,
            ConfigurationOptions settings
            )
        {
            _logger = logger;
            _jobQueryRepository = jobQueryRepository;
            _erpApi = erpApi;
            _timeSheetRepository = timeSheetRepository;
            _mapper = mapper;
            _emailService = emailService;
            _settings = settings;
        }

        public async Task TimeSheetDailySyncAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Starting Daily Job Timesheet Sync...");

            // 1. Fetch all jobs
            var jobs = await _jobQueryRepository.GetAllJobs(cancellationToken);

            if (jobs == null || jobs.Count == 0)
            {
                _logger.LogWarning("No jobs found.");
                return;
            }

            int batchSize = 10;
            int totalJobs = jobs.Count;
            int batchCount = (int)Math.Ceiling((double)totalJobs / batchSize);

            _logger.LogInformation("Total Jobs: {Count}. Processing in {Batches} batches.",
                totalJobs, batchCount);
            (bool TimeSheetResponse, string EmailBody) qResult = (true, string.Empty);
            // 2. Process batches of 10
            for (int i = 0; i < batchCount; i++)
            {
                var batch = jobs
                    .Skip(i * batchSize)
                    .Take(batchSize)
                    .ToList();

                var jobIds = batch
                .Select(j => j.ErpJobId)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .ToList();

                _logger.LogInformation("Processing batch {Current}/{Total}: {Count} job codes.",
                    i + 1, batchCount, jobIds.Count);

                // 3. Fetch timesheets from ERP API
                var timeSheets = await GetJobEmployeeTimesheetsAsync(jobIds, cancellationToken);

                _logger.LogInformation("Fetched {Count} timesheets from ERP API for batch {Current}.",
                   timeSheets.Count, i + 1);
                // 4. Save to DB
                if (timeSheets != null && timeSheets.Count > 0)
                {
                    qResult = await _timeSheetRepository.UpsertJobEmployeeTimeSheetAsync(timeSheets, cancellationToken);
                }

                _logger.LogInformation("Batch {Current} completed.", i + 1);
            }

            _logger.LogInformation("Daily Job Timesheet Sync Completed.");
        }

        private async Task<List<JobEmployeeTimeSheetDto>> GetJobEmployeeTimesheetsAsync(List<string> jobIds, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching timesheets for {Count} job IDs from ERP API.", jobIds.Count);
            _logger.LogDebug("Job IDs: {JobIds}", JsonConvert.SerializeObject(jobIds, Formatting.Indented));
            try
            {
                var jobscodesRequest = new JobTimeSheetRequest
                {
                    JobIDs = jobIds
                    .Where(j => !string.IsNullOrWhiteSpace(j)) // remove null/empty
                    .ToList()
                };

                _logger.LogInformation(JsonConvert.SerializeObject(jobscodesRequest, Formatting.Indented));
                var response = await _erpApi.GetJobEmployeeTimeSheet(jobscodesRequest, cancellationToken);
                _logger.LogInformation("Received {Count} timesheet records from ERP API.", response.Data?.Count ?? 0);
                return response.Data.Select(t => new JobEmployeeTimeSheetDto
                {
                    JobId = t.JobId,
                    Found = t.Found,
                    ProjectFee = t.ProjectFee,
                    BudgetedHours = t.BudgetedHours,
                    ActualHours = t.ActualHours,
                    EP = _mapper.Map<List<EmployeeActualHours>>(t.EP),
                    EQR = _mapper.Map<List<EmployeeActualHours>>(t.EQR),
                    EL = _mapper.Map<List<EmployeeActualHours>>(t.EL),
                    ET = _mapper.Map<List<EmployeeActualHours>>(t.ET)
                }).ToList()

                ?? new List<JobEmployeeTimeSheetDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling ERP API for timesheets.");
                return new List<JobEmployeeTimeSheetDto>();
            }
        }

    }
}
