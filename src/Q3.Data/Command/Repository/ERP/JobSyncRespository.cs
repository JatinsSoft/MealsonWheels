using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WC.Data.Command.Dto;
using WC.Data.Command.Dto.Job;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository.ERP;
using WC.Data.Query.Dto.Admin;
using WC.Data.Shared.Enums;
using Dmsrepository = WC.Data.Command.Entities.Dmsrepository;

namespace WC.Data.Command.Repository.ERP
{
    public class JobSyncRespository : IJobSyncRepository
    {
        private readonly WcEdmsCommandContext _context;
        private readonly ILogger<EmployeeSyncRepository> _logger;

        public JobSyncRespository(WcEdmsCommandContext context, ILogger<EmployeeSyncRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<(SharepointJobResponse Response, List<string> Skipped)> SynchronizeJobAsync(List<JobDto> apiJobs, string documentLibraryPath, string relativePath, string systemUser,
        CancellationToken cancellationToken)
        {
            var response = new SharepointJobResponse();
            var validation = await FilterValidJobsAsync(apiJobs, cancellationToken);

            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                if(validation.ValidJobs.Count == 0)
                {
                    response.Jobs = new List<JobDto>();
                    return (response, new List<string>());
                }
                var latestBusinessUnits = await AddNewBusinessUnitsAndReturnLatest(validation.ValidJobs, cancellationToken);

                _logger.LogInformation("Latest Business Units fetched. Count: {Count}", latestBusinessUnits.Count);
                (var newJobs, var updatedJobs) = await AddUpdateJobs(validation.ValidJobs, latestBusinessUnits, systemUser, cancellationToken);
                _logger.LogInformation("Jobs added/updated. New: {NewCount}, Updated: {UpdatedCount}", newJobs.Count, updatedJobs.Count);
                await SyncJobMembersAsync(validation.ValidJobs, latestBusinessUnits, documentLibraryPath, relativePath, systemUser, cancellationToken);
                
                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("Transaction committed successfully.");
                var newOrPendingJobs = await _context.Jobs
                    .Where(j=>j.IsSharepointStructureCreated !=null && j.IsSharepointStructureCreated ==false)
                    .ToListAsync();

                _logger.LogInformation("Fetched jobs pending SharePoint structure creation. Count: {Count}", newOrPendingJobs.Count);

                foreach (var job in newOrPendingJobs)
                {
                    var jr = await BuildJobResultAsync(job, cancellationToken);

                    _logger.LogInformation("Adding JobDto to response for JobId: {JobId}", job.JobId);
                    response.Jobs.Add(jr);
                }

                foreach (var job in updatedJobs)
                {
                    var jr = await BuildJobResultAsync(job, cancellationToken);

                    _logger.LogInformation("Adding updated JobDto to response for JobId: {JobId}", job.JobId);
                    response.Jobs.Add(jr);
                }
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, $"Error during JobDto synchronization: {ex.Message}");
              
                await transaction.RollbackAsync(cancellationToken);
            }
            
            return (response, validation.Skipped);
        }

        private async Task<(List<JobDto> ValidJobs, List<string> Skipped)> FilterValidJobsAsync(List<JobDto> apiJobs, CancellationToken ct)
        {
            var validJobs = new List<JobDto>();
            var skipped = new List<string>();


            foreach (var apiJob in apiJobs)
            {

                if (apiJob.JobId == null || string.IsNullOrEmpty(apiJob.JobId))
                {
                    _logger.LogWarning("Skipping job with missing JobId: {JobId}", apiJob.JobId);
                    skipped.Add($"JobCode - {apiJob.JobCode}: Missing JobId");
                    await SaveJobSyncFailure(apiJob.JobId, apiJob.JobCode, "Missing JobId in ERP data",true,null,null, ct);
                    continue;
                }
                bool hasEp = apiJob.Ep != null && apiJob.Ep.Any();
                bool hasEl = apiJob.El != null && apiJob.El.Any();

                if (!hasEp || !hasEl)
                {
                    _logger.LogWarning("Skipping job with no EP or EL assigned: {JobId}", apiJob.JobId);
                    skipped.Add($"JobId{apiJob.JobId}: Either EP or EL Not Assigned");
                    await SaveJobSyncFailure(apiJob.JobId, apiJob.JobCode, "Either EP or EL Not Assigned",true,null, null, ct);
                    continue;
                }

                var allEmployeeIds = new List<string>();

                if (apiJob.Ep != null) allEmployeeIds.AddRange(apiJob.Ep.Select(x => x));
                if (apiJob.El != null) allEmployeeIds.AddRange(apiJob.El.Select(x => x));

                var validEmployeeIds = await _context.Users
                    .Where(u => allEmployeeIds.Contains(u.EmployeeId!) && u.IsActive == true)
                    .Select(u => u.EmployeeId!)
                    .ToListAsync(ct);

                var invalidEmployeeIds = allEmployeeIds
                .Except(validEmployeeIds)
                .ToList();

                var invalidIdsString = string.Join(", ", invalidEmployeeIds);


                if (!validEmployeeIds.Any())
                {
                    _logger.LogWarning("Skipping invalidEmployeeIds for: {JobId}", apiJob.JobId);
                    skipped.Add($"JobId {apiJob.JobId}: Missing Employee ID");
                    await SaveJobSyncFailure(apiJob.JobId, apiJob.JobCode,$"Employee IDs not synced via Employee Sync Job: {invalidIdsString}",true, null, null,ct);

                    continue;
                }
                _logger.LogInformation("Valid job found: {JobId}", apiJob.JobId);
                validJobs.Add(apiJob);
            }

            return (validJobs, skipped);
        }

        public async Task<List<BusinessUnitEmailDto>> GetBusinessUnitsAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching Business Units...");

            var query =
            await (from bu in _context.BusinessUnits
                   select new BusinessUnitEmailDto
                   {
                     BusinessUnitId = bu.BusinessUnitId,
                     BusinessUnitName = bu.Name,
                   })
            .Distinct()
            .ToListAsync(cancellationToken);
            _logger.LogInformation("Fetching Business Units with assigned user emails operations Successfull");
            return query;
        }

        public async Task<bool> UpdateSharePointStatusForJob(string jobId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(jobId))
            {
                _logger.LogInformation("{JobId} is null or empty. Cannot update SharePoint status.", jobId);
                return false;
            }
            var dbJob = await _context.Jobs
                .AsTracking()
                .FirstOrDefaultAsync(j => j.ErpJobId.ToLower() == jobId.ToLower());
            
            if(dbJob != null)
            {
                dbJob.IsSharepointStructureCreated = true;

                await _context.SaveChangesAsync(cancellationToken);

                return true;
            }

            return false;
        }

        public async Task<List<string>> GetRnQPillarEmailsByBusinessUnit(string businessUnitName, CancellationToken cancellationToken)
        {
            var rnqPillarEmails = await ( from u in _context.Users
                                          join ur in _context.UserRoles on u.UserId equals ur.UserId
                                          join r in _context.Roles on ur.RoleId equals r.RoleId
                                          join bu in _context.BusinessUnits
                                          on ur.BusinessUnitId equals bu.BusinessUnitId into buJoin
                                          from bu in buJoin.DefaultIfEmpty()
                                          where r.RoleId == (int)Roles.RiskAndQualityPillarLeader
                                          && u.Email != null
                                          && ur.BusinessUnitId != null
                                          && bu.Name == businessUnitName
                                          select u.Email
                                          ).Distinct().ToListAsync(cancellationToken);


            return rnqPillarEmails;
        }

        public async Task<List<string>> GetQrmgEmails(CancellationToken cancellationToken)
        {
            var qrmgEmails = await (from u in _context.Users
                                    join ur in _context.UserRoles on u.UserId equals ur.UserId
                                    join r in _context.Roles on ur.RoleId equals r.RoleId
                                    where r.RoleId == (int)Roles.QualityRiskManagementGroupLeader
                                    && u.Email != null
                                    select u.Email).Distinct().ToListAsync(cancellationToken);

            return qrmgEmails;
        }
        public async Task<string> GetJobAssignmentIdByJob(string jobId, CancellationToken cancellationToken)
        {

            var assessmentId = await ( from job in _context.Jobs
                                       join st in _context.JobStatuses on job.Status equals st.JobStatusId
                                       join dms in _context.Dmsrepositories on job.JobId equals dms.JobId
                                       where job.JobCode == jobId
                                       select dms.Dmsnumber
                                       ).FirstOrDefaultAsync(cancellationToken);

            return assessmentId ?? string.Empty;
        }

        public async Task<string> GetDmsNumber(string jobId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(jobId))
            {
                _logger.LogInformation("JobId is null or empty. Cannot fetch DMS number.");
                return string.Empty;
            }
            try
            {
                var dmsNumber = await (from job in _context.Jobs
                                       join dms in _context.Dmsrepositories on job.JobId equals dms.JobId
                                       where job.ErpJobId == jobId
                                       select dms.Dmsnumber
                                           ).FirstOrDefaultAsync(cancellationToken);
                return dmsNumber ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching DMS number for JobId: {JobId}", jobId);
                throw;
            }
        }

        // Helper to build job result
        private async Task<JobDto> BuildJobResultAsync(Entities.Job job, CancellationToken ct)
        {
            var members = await _context.JobMembers
                .Where(m => m.JobId == job.JobId && m.IsActive)
                .Join(
                 _context.Users,
                 m => m.UserId,
                 u => u.UserId,
                 (m, u) => new
                 {
                     m.JobId,
                     m.RoleId,
                     u.UserId,
                     u.Email
                 }
                 )
                .ToListAsync(ct);

            var ep = members.Where(m => m.RoleId == 1).Select(m => m.Email).Distinct().ToList();
            var el = members.Where(m => m.RoleId == 2).Select(m => m.Email).Distinct().ToList();
            var eqr = members.Where(m => m.RoleId == 4).Select(m => m.Email).Distinct().ToList();

            var bu = await _context.BusinessUnits
                .Where(b => b.BusinessUnitId == job.BusinessUnitId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync(ct) ?? string.Empty;

            return new JobDto
            {
                ErpJobId = job.ErpJobId,
                Bu = bu,
                Ep = ep,
                El = el,
                Eqr = eqr,
                JobCode = job.JobCode,
                ClientName = job.ClientName
            };
        }


        private async Task  SyncJobMembersAsync(List<JobDto> apiJobs, List<Entities.BusinessUnit> latestBusinessUnits,string basePath, string relative,  string systemUser, CancellationToken cancellationToken)
        {
                const int batchSize = 10;
            var now = DateTime.Now;
                var systemUserId = await _context.Users.Where(u => u.Email == systemUser).Select(u => u.UserId).FirstOrDefaultAsync();

                var modifiedJobIds = new HashSet<int>();

                // Load all users and job members in one go for performance
                var dbUsersList = await _context.Users.Where(u => u.IsActive == true && u.EmployeeId != null && u.Email != null)
                    .Select(u => new UserEmailRecord
                    {
                        EmployeeId = u.EmployeeId!.Trim(),
                        Email = u.Email!,
                        UserId = u.UserId
                    }).ToListAsync(cancellationToken);

                // Convert to dictionary for fast lookups by EmployeeId
                var dbUsers = dbUsersList.GroupBy(u => u.Email.Trim()).ToDictionary(g => g.Key, g => g.First());
            foreach (var batch in apiJobs.Chunk(batchSize))
            {
                foreach (var apiJob in apiJobs)
                {
                    try
                    {
                        var job = await _context.Jobs.FirstAsync(j => j.ErpJobId == apiJob.JobId);

                        // --- STEP 1: Load existing active members for this job
                        var existingMembers = await _context.JobMembers.Where(m => m.JobId == job.JobId && m.IsActive).ToListAsync();

                        // --- STEP 2: Prepare incoming members grouped by Role
                        var incomingMembers = new List<(int RoleId, int UserId)>();

                        // EP = RoleId 1
                        if (apiJob.Ep != null)
                        {
                            var epList = await GetEmailsFromEmployeeCode(apiJob.Ep, cancellationToken);

                            _logger.LogInformation("Incoming Members for EP List: {Emails}", string.Join(", ", epList.Select(x => $"(Email:{x})")));


                            incomingMembers.AddRange(epList
                                .Where(e => e != null && dbUsers.ContainsKey(e))
                                .Select(e => (1, dbUsers[e!].UserId)));


                            _logger.LogInformation("Incoming Members for EP {Ep}: {Members}", string.Join(", ", apiJob.Ep), string.Join(", ", incomingMembers.Select(x => $"(Role:{x.RoleId}, User:{x.UserId})")));

                        }

                        // EL = RoleId 2
                        if (apiJob.El != null)
                        {
                            var elList = await GetEmailsFromEmployeeCode(apiJob.El, cancellationToken);

                            _logger.LogInformation("Incoming Members for EL List: {Emails}", string.Join(", ", elList.Select(x => $"(Email:{x})")));

                            incomingMembers.AddRange(
                                elList
                                .Where(dbUsers.ContainsKey)
                                .Select(id => (2, dbUsers[id].UserId)));

                            _logger.LogInformation("Incoming Members for EL {El}: {Members}", string.Join(", ", apiJob.El), string.Join(", ", incomingMembers.Select(x => $"(Role:{x.RoleId}, User:{x.UserId})")));
                        }

                        // EQR = RoleId 3
                        if (apiJob.Eqr != null)
                        {
                            var eqrList = await GetEmailsFromEmployeeCode(apiJob.Eqr, cancellationToken);

                            _logger.LogInformation("Incoming Members for EQR List: {Emails}", string.Join(", ", eqrList.Select(x => $"(Email:{x})")));

                            incomingMembers.AddRange(
                               eqrList
                                .Where(dbUsers.ContainsKey)
                                .Select(id => (4, dbUsers[id].UserId)));

                            _logger.LogInformation("Incoming Members for EQR {Eqr}: {Members}", string.Join(", ", apiJob.Eqr), string.Join(", ", incomingMembers.Select(x => $"(Role:{x.RoleId}, User:{x.UserId})")));
                        }

                        // --- STEP 3: Find which members to deactivate or add

                        // Find members to deactivate (present in DB but not in ERP for same role)
                        var membersToDeactivate = existingMembers
                            .Where(m => !incomingMembers.Any(im => im.RoleId == m.RoleId && im.UserId == m.UserId))
                            .ToList();

                        foreach (var member in membersToDeactivate)
                        {
                            member.IsActive = false;
                            member.UpdatedAt = now;
                            member.UpdatedBy = systemUserId;
                        }

                        // Find new members (present in ERP but not in DB)

                        var businessUnit = latestBusinessUnits.First(bu => bu.Name.ToLower() == apiJob.Bu.ToLower());

                        var newMembers = incomingMembers
                            .Select(im => new Entities.JobMember
                            {
                                JobId = job.JobId,
                                RoleId = im.RoleId,
                                UserId = im.UserId,
                                BusinessUnitId = businessUnit.BusinessUnitId,
                                IsActive = true,
                                CreatedAt = now,
                                CreatedBy = systemUserId
                            })
                            .ToList();

                        if (newMembers.Any() && !_context.JobMembers.Any(jmb => jmb.JobId == job.JobId))
                        {
                            await _context.JobMembers.AddRangeAsync(newMembers, cancellationToken);
                        }

                        if (!_context.JobSectionMappings.Any(map => map.JobId == job.JobId))
                        {
                            await DoJobSectionMappingsAsync(job.JobId, apiJob.JobId, apiJob.Bu, relative, cancellationToken);
                        }

                        var dmsResult = await CreateDMSNumberAsync(job.JobId, cancellationToken);
                        if(dmsResult.isDmsCreated)
                        {
                            await SaveJobSyncSuccess(apiJob.JobId, apiJob.JobCode, false, true, false, cancellationToken, dmsResult.dmsNumber);
                        }
                       
                        await _context.SaveChangesAsync(cancellationToken);
                    }

                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error syncing job members for JobId: {JobId}, JobCode: {JobCode}, Message: {Message}", apiJob.JobId, apiJob.JobCode, ex.Message);
                        await SaveJobSyncFailure(apiJob.JobId, apiJob.JobCode, $"Error While Saving Job Members in Database: {ex.Message}", null, true, null, cancellationToken);
                        continue;
                    }
                }
            }
        }

        private async Task<List<string>> GetEmailsFromEmployeeCode(List<string> employeeCodes, CancellationToken cancellationToken)
        {
            var emails = await _context.Users
            .Where(u => employeeCodes.Contains(u.EmployeeId!) && u.IsActive == true)
            .Select(u => u.Email)
            .ToListAsync(cancellationToken);

            return emails;
        }

        private async Task DoJobSectionMappingsAsync(int jobId, string erpJobId, string businessUnit, string basePath, CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            // Load existing mappings for this job
            var existing = await _context.JobSectionMappings
                .Where(j => j.JobId == jobId)
                .ToListAsync(cancellationToken);

            var newMappings = new List<Entities.JobSectionMapping>();

            for (int sectionId = 1; sectionId <= 8; sectionId++)
            {
                var relative = $"{basePath}/{NormalizeScope(businessUnit)}/{NormalizeScope(erpJobId)}/Section{sectionId}/";

                _logger.LogInformation("Normalized relative  path for Sections mapping - {Relative}", relative);

                bool exists = existing.Any(e =>
                    e.SectionId == sectionId &&
                    e.RelativeUrlForUpload == relative
                );

                if (!exists)
                {
                    newMappings.Add(new Entities.JobSectionMapping
                    {
                        JobId = jobId,
                        SectionId = sectionId,
                        RelativeUrlForUpload = relative,
                        Description = null,
                        CreatedAt = now
                    });
                }
            }

            if (newMappings.Any())
            {
                var mappingLog = string.Join(", ",newMappings.Select(m =>
                $"(JobId:{m.JobId}, SectionId:{m.SectionId}, Url:{m.RelativeUrlForUpload})"));

                _logger.LogInformation("New JobSectionMappings: {Mappings}", mappingLog);

                await _context.JobSectionMappings.AddRangeAsync(newMappings, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }


        private async Task<(bool isDmsCreated, string dmsNumber)> CreateDMSNumberAsync(int jobId, CancellationToken cancellationToken)
        {
                // Check if DMS already exists for this JobDto
                var existing = await _context.Dmsrepositories
                    .FirstOrDefaultAsync(x => x.JobId == jobId, cancellationToken);

                if (existing != null)
                {
                    return (false, existing.Dmsnumber ?? string.Empty);
                }

                // Get the latest DMS number to find the next sequence
                var lastRecord = await _context.Dmsrepositories
                    .OrderByDescending(x => x.Dmsid)
                    .FirstOrDefaultAsync(cancellationToken);

                int nextNumber = 1;
                if (lastRecord != null)
                {
                    var lastNumPart = lastRecord.Dmsnumber?.Replace("DMS-", "") ?? "0";
                    if (int.TryParse(lastNumPart, out var parsedNum))
                        nextNumber = parsedNum + 1;
                }

                string newDmsNumber = $"DMS-{nextNumber:D6}";

                // Create the new DMS record
                var entity = new Dmsrepository
                {
                    Dmsnumber = newDmsNumber,
                    JobId = jobId,
                    CreatedAt = DateTime.Now,
                    ArchivedAt = DateTime.Now // set only if needed
                };

                _context.Dmsrepositories.Add(entity);

                _logger.LogInformation("Creating DMS Repository -> DmsNumber: {DmsNumber}, JobId: {JobId}, CreatedAt: {CreatedAt}, ArchivedAt: {ArchivedAt}", entity.Dmsnumber, entity.JobId, entity.CreatedAt, entity.ArchivedAt);

                var result = await _context.SaveChangesAsync(cancellationToken);
                if (result > 0)
                    return (true, entity.Dmsnumber);
                return (false, string.Empty);

        }

        private async Task<List<Entities.BusinessUnit>> AddNewBusinessUnitsAndReturnLatest(List<JobDto> apiJobs, CancellationToken cancellationToken)
        {
            var uniqueBusinessUnitsInJobs = apiJobs.Select(j => j.Bu).Where(bu => !string.IsNullOrEmpty(bu)).Distinct().ToList();
            var existingBusInessUnitsInDatabase = await _context.BusinessUnits.Select(b => b.Name).ToListAsync(cancellationToken);

            var newBusinessUnits = uniqueBusinessUnitsInJobs.Except(existingBusInessUnitsInDatabase, StringComparer.OrdinalIgnoreCase).ToList();

            if (newBusinessUnits.Any())
            {
                var newBusinessEntities = newBusinessUnits.Select(bu => new Entities.BusinessUnit { Name = bu }).ToList();

                _context.BusinessUnits.AddRange(newBusinessEntities);

                await _context.SaveChangesAsync(cancellationToken);
            }

            return await _context.BusinessUnits.ToListAsync(cancellationToken);
        }

        private async Task<(List<Entities.Job> newJobs, List<Entities.Job> updatedJobs)> AddUpdateJobs(List<JobDto> apiJobs, List<Entities.BusinessUnit> allBusinessUnits, string systemUser, CancellationToken cancellationToken)
        {
            const int batchSize = 10;
            var newJobs = new List<Entities.Job>();
            var updatedJobs = new List<Entities.Job>();
            
                var systemUserId = await _context.Users.Where(u => u.Email == systemUser).Select(u => u.UserId).FirstOrDefaultAsync();
            foreach(var batch in apiJobs.Chunk(batchSize))
            {
                foreach (var apiJob in batch)
                {
                    try
                    {
                        var dbJob = await _context.Jobs.AsTracking().FirstOrDefaultAsync(j => j.ErpJobId == apiJob.JobId);

                        if (dbJob == null)
                        {
                            int businessUnitId = allBusinessUnits
                                .First(x => x.Name.ToLower() == apiJob.Bu.ToLower())
                                .BusinessUnitId;

                            var newJob = new Entities.Job
                            {
                                ErpJobId = apiJob.JobId,
                                JobCode = apiJob.JobCode,
                                JobName = apiJob.JobName,
                                BusinessUnitId = businessUnitId,
                                ClientName = apiJob.ClientName,
                                Solution = apiJob.Solution,
                                CreatedAt = DateTime.Now,
                                Erpstatus = apiJob.JobCodeStatus,
                                Status = apiJob.JobCodeStatus.Equals("close", StringComparison.OrdinalIgnoreCase)
                                         ? (int)JobStatusEnums.Archive
                                         : (int)JobStatusEnums.Open,
                                IsHistorical = false,
                                BudgetedHours = apiJob.BudgetedHours,
                                ActualHours = apiJob.ActualHours,
                                IsSharepointStructureCreated = false,
                                Location = apiJob.Location,
                                IsReopened = false
                            };

                            newJobs.Add(newJob);
                            _context.Jobs.Add(newJob);
                        }
                        else
                        {
                            bool changed =
                                dbJob.BudgetedHours != apiJob.BudgetedHours ||
                                dbJob.ActualHours != apiJob.ActualHours ||
                                !string.Equals(dbJob.Erpstatus, apiJob.JobCodeStatus, StringComparison.OrdinalIgnoreCase);

                            if (changed)
                            {
                                dbJob.BudgetedHours = apiJob.BudgetedHours;
                                dbJob.ActualHours = apiJob.ActualHours;
                                dbJob.Status = apiJob.JobCodeStatus.Equals("close", StringComparison.OrdinalIgnoreCase)
                                               ? (int)JobStatusEnums.Archive
                                               : (int)JobStatusEnums.Open;
                                dbJob.Erpstatus = apiJob.JobCodeStatus;
                                dbJob.UpdatedAt = DateTime.Now;

                                updatedJobs.Add(dbJob);
                            }
                        }
                        await _context.SaveChangesAsync(cancellationToken);
                        await SaveJobSyncSuccess(apiJob.JobId, apiJob.JobCode, true, false, false, cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        await SaveJobSyncFailure(apiJob.JobId, apiJob.JobCode, $"Failure while saving in Database: {ex.Message}", true, null, null, cancellationToken);
                        _context.ChangeTracker.Clear();
                        continue;
                    }
                }
            }
                

                foreach (var job in newJobs.Concat(updatedJobs))
                {
                    var auditLog = new JobStatusHistoryAuditLog
                    {
                        JobId = job.JobId,                  // EF will assign JobId after SaveChanges
                        JobStatusId = job.Status,
                        PerformedByUserId = systemUserId,              // or your request user
                        RoleId = (int)Roles.Administrator,                         // or from caller
                        Timestamp = DateTime.Now,
                        Remark = $"Job updated on {DateTime.Now}"
                    };

                    _context.JobStatusHistoryAuditLogs.Add(auditLog);
                }

                // Persist job inserts/updates so JobIds are available for members sync
                await _context.SaveChangesAsync(cancellationToken);

                return (newJobs, updatedJobs);
        }

        public async Task<bool> SaveJobSyncFailure(string jobId, string jobCode, string reason, bool? isJobCommit, bool? isJobMemberCommit, bool? isSharepointSynced, CancellationToken cancellationToken)
        {
            try
            {
                var failureLog = new Entities.JobSyncFailureLog
                {
                    JobId = jobId,
                    JobCode = jobCode,
                    Reason = reason,
                    IsJobCommit = isJobCommit,
                    IsJobMemberCommit = isJobMemberCommit,
                    IsSharepointSynced = isSharepointSynced,
                    CreatedAt = DateTime.Now
                };
                _context.JobSyncFailureLogs.Add(failureLog);
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Job Sync Failure for JobId: {JobId}, JobCode: {JobCode}", jobId, jobCode);
                return false;
            }
        }

        public async Task<bool> SaveJobSyncSuccess(string jobId, string jobCode,  bool isJobCommit, bool isJobMemberCommit, bool isSharepointSynced, CancellationToken cancellationToken, string dmsNumber = "")
        {
            try
            {
                var successLog = new Entities.JobSyncSuccessLog
                {
                    JobId = jobId,
                    JobCode = jobCode,
                    DmsNumber = dmsNumber,
                    IsJobCommit = isJobCommit,
                    IsJobMemberCommit = isJobMemberCommit,
                    IsSharepointSynced = isSharepointSynced,
                    CreatedAt = DateTime.Now
                };
                _context.JobSyncSuccessLogs.Add(successLog);
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving Job Sync Failure for JobId: {JobId}, JobCode: {JobCode}", jobId, jobCode);
                return false;
            }
        }

        public static string NormalizeScope(string scope)
        {
            if (string.IsNullOrEmpty(scope))
                return "unknown";

            return scope
                .Replace("/", "_")
                .Replace(".", "_")
                .Replace(":", "_")
                .Replace("*", "_")
                .Replace("<", "_")
                .Replace(">", "_")
                .Replace("?", "_")
                .Replace("/", "_")
                .Replace("|", "_")
                .Replace(",", "_")
                .Replace("'", "_")
                .Replace(" ", "_");
        }
    }
    public class UserEmailRecord
    {
        public string EmployeeId { get; set; }
        public string Email { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
