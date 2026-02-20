using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using System.Text;
using WC.Data.Command.Dto;
using WC.Data.Command.Dto.Job;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using static WC.Data.Shared.Constants.AppConstants;

namespace WC.Data.Command.Repository
{
    public class JobCommandRepository : IJobCommandRepository
    {
        private readonly WcEdmsCommandContext _wcEdmsContext;

        private readonly ILogger<JobCommandRepository> _logger;


        public JobCommandRepository(WcEdmsCommandContext context, ILogger<JobCommandRepository> logger)
        {
            _wcEdmsContext = context;
            _logger = logger;
        }

        public async Task<bool> SaveDescriptionAsync(int jobId, int sectionId, string description, CancellationToken ct)
        {
            var jobSectionMapping = await _wcEdmsContext.JobSectionMappings.AsTracking().FirstOrDefaultAsync(jsm => jsm.JobId == jobId && jsm.SectionId == sectionId, ct);

            if (jobSectionMapping != null)
            {
                jobSectionMapping.Description = description;
                return await _wcEdmsContext.SaveChangesAsync(ct) > 0;
            }

            return false;
        }



        public async Task<bool> AddCommentAsync(Comment comment, CancellationToken ct)

        {

            comment.CreatedAt = DateTime.Now;

            if (comment.ParentCommentId.HasValue && comment.ParentCommentId.Value > 0)
            {

                var parentComment = await _wcEdmsContext.Comments

                    .FirstOrDefaultAsync(c => c.CommentId == comment.ParentCommentId
                        && c.JobId == comment.JobId
                        && c.SectionId == comment.SectionId, ct);

                if (parentComment == null)

                    return false;

                bool alreadyHasReply = await _wcEdmsContext.Comments

                    .AnyAsync(c => c.ParentCommentId == comment.ParentCommentId, ct);

                if (alreadyHasReply)

                    return false;

                parentComment.IsResolved = true;

                comment.IsResolved = true;

                _wcEdmsContext.Entry(parentComment).Property(p => p.IsResolved).IsModified = true;

                _wcEdmsContext.Comments.Add(comment);

                await _wcEdmsContext.SaveChangesAsync(ct);

                return true;

            }

            comment.IsResolved = false;

            _wcEdmsContext.Comments.Add(comment);
            await DeactivateSignOffsAsync(comment.JobId, comment.SectionId, ct);

            await _wcEdmsContext.SaveChangesAsync(ct);

            return true;

        }

        public async Task<(bool IsSuccess, int RoleId)> AddSignOffAsync(SignOff signOff, CancellationToken cancellationToken)
        {
            signOff.SignedAt = DateTime.Now;
            signOff.IsActive = true;

            _wcEdmsContext.SignOffs.Add(signOff);
            await _wcEdmsContext.SaveChangesAsync(cancellationToken);

            return (IsSuccess: true, RoleId: signOff.RoleId);
        }

        public async Task<bool> CloseJobAsync(int jobId, int sectionId, CancellationToken ct)
        {
            var job = await _wcEdmsContext.Jobs
                .Include(j => j.JobMembers)
                .FirstOrDefaultAsync(j => j.JobId == jobId, ct);
            if (job != null)
            {
                var jobHasEqr = job.JobMembers.Any(jm => jm.RoleId == (int)Roles.EngagementQualityReviewer && jm.IsActive);
                //check signOffs
                var signOffs = await _wcEdmsContext.SignOffs.Where(x => x.JobId == jobId && x.SectionId == sectionId && x.IsActive).ToListAsync(ct);

                var signOffCountForJobClosure = jobHasEqr ? NumberConstants.Three : NumberConstants.Two;
                if (signOffs.Count == signOffCountForJobClosure && signOffs.Select(x => x.RoleId).Distinct().Count() == signOffCountForJobClosure)
                {
                    job.Status = (int)JobStatusEnums.Close;
                    _wcEdmsContext.Entry(job).Property(x => x.Status).IsModified = true;
                    await _wcEdmsContext.SaveChangesAsync(ct);

                    return true;
                }
            }
            return false;
        }


        public async Task<bool> UpdateFinalDeclarationAsync(Job job, CancellationToken cancellationToken)
        {
            var existingJob = await _wcEdmsContext.Jobs
                .FirstOrDefaultAsync(j => j.JobId == job.JobId, cancellationToken);

            if (existingJob == null)
                return false;

            existingJob.DraftDeliverableDate = job.DraftDeliverableDate;
            existingJob.FinalDeliverableDate = job.FinalDeliverableDate;
            existingJob.UpdatedAt = DateTime.Now;

            _wcEdmsContext.Jobs.Update(existingJob);
            await _wcEdmsContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task DeactivateSignOffsAsync(int jobId, int sectionId, CancellationToken ct)
        {
            // reset signoff for section where comments are added and for final declaration section
            var sectionIds = new List<int> { sectionId };
            if (sectionId != (int)SectionEnums.Supplement)
            {
                sectionIds.Add((int)SectionEnums.FinalDeclaration);
            }

            var activeSignOffs = await _wcEdmsContext.SignOffs
                .Where(s => s.JobId == jobId && sectionIds.Contains(s.SectionId) && s.IsActive)
                .ToListAsync(ct);

            foreach (var s in activeSignOffs)
            {
                s.IsActive = false;
                _wcEdmsContext.Entry(s).Property(x => x.IsActive).IsModified = true;
            }

            await _wcEdmsContext.SaveChangesAsync(ct);
        }

        public async Task DeactivateDocumentLevelSignOffsAsync(int documentId, CancellationToken ct)
        {
            // reset signoff for section where comments are added and for final declaration section
            var activeSignOffs = await _wcEdmsContext.DeliverableInterimSectionSignOffs
                .Where(s => s.DocumentId == documentId && s.IsActive)
                .ToListAsync(ct);

            foreach (var s in activeSignOffs)
            {
                s.IsActive = false;
                _wcEdmsContext.Entry(s).Property(x => x.IsActive).IsModified = true;
            }

            await _wcEdmsContext.SaveChangesAsync(ct);
        }

        public async Task<JobReopenRequest?> GetByJobIdAsync(int jobId, CancellationToken ct)
        {
            return await _wcEdmsContext.JobReopenRequests.Where(x => x.JobId == jobId
                                 && x.JobReopenActionTypeId == (int)JobReopenActionTypeEnum.RequestRaised)
                                .OrderByDescending(x => x.CreatedAt)
                                .FirstOrDefaultAsync(ct);
        }

        public async Task<Job?> GetJobAsync(int jobId, CancellationToken ct)
        {
            return await _wcEdmsContext.Jobs
                .Include(j => j.Dmsrepositories)
                .FirstOrDefaultAsync(x => x.JobId == jobId, ct);
        }

        public async Task<int?> GetUserRoleIdAsync(int userId, CancellationToken ct)
        {
            return await _wcEdmsContext.UserRoles
                .Where(u => u.UserId == userId && u.IsActive)
                .Select(u => (int?)u.RoleId)
                .FirstOrDefaultAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct)
        {
            await _wcEdmsContext.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateReopenRequestAsync(JobReopenRequest reopenReq, string rejectionReason, short actionTypeId, int modifiedBy, CancellationToken ct)
        {
            reopenReq.RejectionReason = rejectionReason;
            reopenReq.JobReopenActionTypeId = actionTypeId;
            reopenReq.ModifiedAt = DateTime.Now;
            reopenReq.ModifiedBy = modifiedBy;

            var entry = _wcEdmsContext.Entry(reopenReq);

            entry.Property(x => x.RejectionReason).IsModified = true;
            entry.Property(x => x.JobReopenActionTypeId).IsModified = true;
            entry.Property(x => x.ModifiedAt).IsModified = true;
            entry.Property(x => x.ModifiedBy).IsModified = true;

            return await _wcEdmsContext.SaveChangesAsync(ct) > 0;
        }
        public async Task UpdateJobStatusToOpenAsync(int jobId, int modifiedByUserId, CancellationToken ct)
        {
            var job = await _wcEdmsContext.Jobs.FirstOrDefaultAsync(j => j.JobId == jobId, ct);
            if (job == null)
                throw new InvalidOperationException($"Job with Id {jobId} not found.");

            job.Status = (int)JobStatusEnums.Open;
            _wcEdmsContext.Entry(job).Property(x => x.Status).IsModified = true;
            job.UpdatedAt = DateTime.Now;

            // Set IsReopened = 1 
            job.IsReopened = true;
            _wcEdmsContext.Entry(job).Property(x => x.IsReopened).IsModified = true;

            await _wcEdmsContext.SaveChangesAsync(ct);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct)
        {
            return await _wcEdmsContext.Database.BeginTransactionAsync(ct);
        }


        public async Task<(string? epEmail, List<string> allEmails)> GetJobMembersEmailsAsync(int jobId, CancellationToken ct)
        {
            var members = await _wcEdmsContext.JobMembers
                .AsNoTracking()
                .Include(jm => jm.User)
                .Where(jm => jm.JobId == jobId && jm.IsActive)
                .Select(jm => new
                {
                    jm.RoleId,
                    jm.User.Email
                })
                .ToListAsync(ct);

            var epEmail = members.FirstOrDefault(m => m.RoleId == (int)Roles.EngagementPartner)?.Email;

            var allEmails = members
                .Where(m => !string.IsNullOrEmpty(m.Email) && m.Email != epEmail)
                .Select(m => m.Email!)
                .ToList();

            if (!string.IsNullOrEmpty(epEmail))
                allEmails.Insert(0, epEmail);

            return (epEmail, allEmails);
        }

        public async Task<string?> ExtractFirstNameFromEmail(string email, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;

            var name = await _wcEdmsContext.Users
                       .Where(u => u.Email.ToLower() == email.ToLower() && u.IsActive == true)
                       .Select(u => u.Name)
                       .FirstOrDefaultAsync(ct);

            return string.IsNullOrWhiteSpace(name) ? null : name;
        }


        public async Task<(bool IsSuccess, int RoleId)> AddDeliverableInterimSectionSignOffAsync(
            DeliverableInterimSectionSignOff signOff, CancellationToken cancellationToken)
        {
            signOff.SignedAt = DateTime.Now;
            signOff.IsActive = true;

            _wcEdmsContext.DeliverableInterimSectionSignOffs.Add(signOff);
            await _wcEdmsContext.SaveChangesAsync(cancellationToken);

            return (true, signOff.RoleId);
        }


        public async Task<bool> AddReopenRequestAsync(JobReopenRequest request, CancellationToken ct)
        {
            await _wcEdmsContext.JobReopenRequests.AddAsync(request, ct);
            return await _wcEdmsContext.SaveChangesAsync(ct) > 0;
        }

        public async Task<HistoricalJob?> GetHistoricalJobByIdAsync(int historicalJobId, CancellationToken ct)
        {
            if (historicalJobId <= 0)
            {
                _logger.LogWarning("GetHistoricalJobByIdAsync called with invalid historicalJobId: {HistoricalJobId}", historicalJobId);
                return new HistoricalJob();
            }
            HistoricalJob getHistorical = null;

            getHistorical = await _wcEdmsContext.HistoricalJobs.AsNoTracking().FirstOrDefaultAsync(j => j.HistoricalJobId == historicalJobId, ct);

            //Check for Jobs Table

            var existingJob = await _wcEdmsContext.Jobs.AnyAsync(j => j.ErpJobId == getHistorical!.JobId, ct);

            if (existingJob)
            {
                _logger.LogInformation("Job already exists in Jobs table: {ErpJobId}", getHistorical!.JobId);
                return new HistoricalJob();
            }

            return getHistorical;
        }

        public async Task<(string ErpJobId, string BusinessUnitName)> GetErpJobIdAndBusinessUnitNameAsync(int jobId)
        {
            var data = await _wcEdmsContext.Jobs
                .Where(j => j.JobId == jobId)
                .Select(j => new ValueTuple<string, string>(
                    j.ErpJobId,
                    j.BusinessUnit.Name
                ))
                .FirstOrDefaultAsync();

            data.Item2 = NormalizeScope(data.Item2);
            return data;
        }

        public async Task<(bool IsSuccess, Job Job, string BuName)> InsertJobFromHistoricalAsync(Job job, CancellationToken ct)
        {
            string BuName = "";
            if (job == null)
            {
                _logger.LogWarning("InsertJobFromHistoricalAsync called with null job.");
                return (false, new Job(), string.Empty);
            }
            try
            {
                BuName = await _wcEdmsContext.BusinessUnits
                      .AsNoTracking()
                      .Where(bu => bu.BusinessUnitId == job.BusinessUnitId)
                      .Select(bu => bu.Name)
                      .FirstOrDefaultAsync();

                _wcEdmsContext.Jobs.Add(job);
                await _wcEdmsContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cannot Insert Job");
                return (false, job, string.Empty);
            }

            return (true, job, BuName);
        }


        public async Task<IEnumerable<JobMemberInfo>> GetHistoricalMembersAsync(int jobId, int buId, CancellationToken ct)
        {
            var historicalJob = await _wcEdmsContext.HistoricalJobs
                .FirstOrDefaultAsync(h => h.HistoricalJobId == jobId, ct);

            if (historicalJob == null)
            {
                _logger.LogWarning("Historical job with ID {JobId} not found.", jobId);
                return Enumerable.Empty<JobMemberInfo>();
            }


            var members = new List<JobMemberInfo>();

            if (!string.IsNullOrWhiteSpace(historicalJob.EpId))
                members.Add(new JobMemberInfo(historicalJob.EpId, (int)Roles.EngagementPartner, buId));

            if (!string.IsNullOrWhiteSpace(historicalJob.ElId))
                members.Add(new JobMemberInfo(historicalJob.ElId, (int)Roles.EngagementLeader, buId));

            if (!string.IsNullOrWhiteSpace(historicalJob.EqrId))
                members.Add(new JobMemberInfo(historicalJob.EqrId, (int)Roles.EngagementQualityReviewer, buId));

            _logger.LogInformation("Fetched {Count} historical members for JobId {JobId}.", members.Count, jobId);

            return members;
        }

        public async Task<bool> InsertJobMembersAsync(int historicalId, int jobNewId, int buId, int createdBy, CancellationToken ct)
        {
                // Get historical members
                var members = await GetHistoricalMembersAsync(historicalId, buId, ct);

                if (!members.Any())
                {
                    _logger.LogWarning("No members found in historical job with JobId {JobId}. Nothing to insert.", historicalId);
                    return false;
                }

                var employeeIds = members.Select(x => x.EmployeeId).ToList();
                var users = await _wcEdmsContext.Users.Where(e => employeeIds.Contains(e.EmployeeId)).ToListAsync(ct);

                if (!users.Any())
                {
                    _logger.LogWarning("No users found in DMS for historical job with JobId {JobId}. Nothing to insert.", historicalId);
                    return false;
                }

                if (users.Count < members.Count())
                {
                    _logger.LogWarning("Some users not found in DMS for historical job with JobId {JobId}. Skipping insert.", historicalId);
                    return false;
                }

                // Prepare JobMembers entities to insert
                var jobMembers = members.Select(m => new JobMember
                {
                    JobId = jobNewId,
                    UserId = users.FirstOrDefault(x => x.EmployeeId == m.EmployeeId)?.UserId ?? 0,
                    RoleId = m.RoleId,
                    BusinessUnitId = m.BusinessUnitId,
                    CreatedAt = DateTime.Now,
                    CreatedBy = createdBy
                }).ToList();

                // Insert into JobMembers table
                await _wcEdmsContext.JobMembers.AddRangeAsync(jobMembers.Where(x => x.UserId > NumberConstants.Zero), ct);
                await _wcEdmsContext.SaveChangesAsync(ct);

                _logger.LogInformation($"Inserted {jobMembers.Count} members into JobMembers for JobId {jobNewId}.");

                return true;
        }

        public async Task DoJobSectionMappingsAsync(int jobId, string jobCode, string businessUnit, string basePath, CancellationToken cancellationToken)
        {
            var now = DateTime.Now;

            // Load existing mappings for this job
            var existing = await _wcEdmsContext.JobSectionMappings
                .Where(j => j.JobId == jobId)
                .ToListAsync(cancellationToken);

            var newMappings = new List<Entities.JobSectionMapping>();

            for (int sectionId = 1; sectionId <= 8; sectionId++)
            {
                var relative = $"{basePath}/{NormalizeScope(businessUnit)}/{NormalizeScope(jobCode)}/Section{sectionId}/";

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
                var mappingLog = string.Join(", ", newMappings.Select(m =>
                $"(JobId:{m.JobId}, SectionId:{m.SectionId}, Url:{m.RelativeUrlForUpload})"));

                _logger.LogInformation("New JobSectionMappings: {Mappings}", mappingLog);

                await _wcEdmsContext.JobSectionMappings.AddRangeAsync(newMappings, cancellationToken);
                await _wcEdmsContext.SaveChangesAsync(cancellationToken);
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

        public async Task<bool> CreateDMSNumberAsync(int jobId, CancellationToken cancellationToken)
        {
            // Check if DMS already exists for this JobDto
            var existing = await _wcEdmsContext.Dmsrepositories
                .FirstOrDefaultAsync(x => x.JobId == jobId, cancellationToken);

            if (existing != null)
            {
                return true;
            }

            // Get the latest DMS number to find the next sequence
            var lastRecord = await _wcEdmsContext.Dmsrepositories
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

            _wcEdmsContext.Dmsrepositories.Add(entity);

            _logger.LogInformation("Creating DMS Repository -> DmsNumber: {DmsNumber}, JobId: {JobId}, CreatedAt: {CreatedAt}, ArchivedAt: {ArchivedAt}", entity.Dmsnumber, entity.JobId, entity.CreatedAt, entity.ArchivedAt);

            var result = await _wcEdmsContext.SaveChangesAsync(cancellationToken);
            if (result > 0)
                return true;
            return false;
        }

        public async Task<List<string>> GetJobMemberEmailsAsync(int jobId, CancellationToken ct)
        {
            try
            {
                var emails = await _wcEdmsContext.JobMembers
                    .Where(jm => jm.JobId == jobId)
                    .Join(
                        _wcEdmsContext.Users,
                        jm => jm.UserId,
                        u => u.UserId,
                        (jm, u) => u.Email
                    )
                    .Where(email => !string.IsNullOrEmpty(email))
                    .ToListAsync(ct);

                _logger.LogInformation("Fetched {Count} emails for JobId {JobId}.", emails.Count, jobId);

                return emails;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching emails for JobId {JobId}.", jobId);
                return new List<string>();
            }
        }
        public async Task<List<string>> GetEmailsByUserIdsAsync(List<int> userIds, CancellationToken cancellationToken)
        {
            if (userIds == null || userIds.Count == 0)
                return new List<string>();

            return await _wcEdmsContext.Users               // your DbContext
                .Where(u => userIds.Contains(u.UserId) && u.Email != null)
                .Select(u => u.Email)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<string>> GetQrmgEmails(CancellationToken cancellationToken)
        {
            var qrmgEmails = await (from u in _wcEdmsContext.Users
                                    join ur in _wcEdmsContext.UserRoles on u.UserId equals ur.UserId
                                    join r in _wcEdmsContext.Roles on ur.RoleId equals r.RoleId
                                    where r.RoleId == (int)Roles.QualityRiskManagementGroupLeader
                                    && u.Email != null
                                    select u.Email).Distinct().ToListAsync(cancellationToken);

            return qrmgEmails;
        }
        public async Task<List<string>> GetRnQPillarEmailsByBusinessUnit(string businessUnitName, CancellationToken cancellationToken)
        {
            var rnqPillarEmails = await (from u in _wcEdmsContext.Users
                                         join ur in _wcEdmsContext.UserRoles on u.UserId equals ur.UserId
                                         join r in _wcEdmsContext.Roles on ur.RoleId equals r.RoleId
                                         join bu in _wcEdmsContext.BusinessUnits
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

        public async Task<bool> MarkHistoricalJobDmsCreatedAsync(int historicalJobId, CancellationToken ct)
        {
            var historicalJob = await _wcEdmsContext.HistoricalJobs
                .FirstOrDefaultAsync(h => h.HistoricalJobId == historicalJobId, ct);

            if (historicalJob == null)
            {
                _logger.LogWarning("HistoricalJob not found for ID {historicalJobId}", historicalJobId);
                return false;
            }

            historicalJob.IsDmsCreated = true;
            historicalJob.UpdatedAt = DateTime.Now;

            _logger.LogInformation(
                "Updating HistoricalJob → HistoricalJobId: {HistoricalJobId}, IsDmsCreated: true",
                historicalJobId
            );
            int saveResult = 0;
            try
            {
                _wcEdmsContext.Entry(historicalJob).State = EntityState.Modified;
                saveResult = await _wcEdmsContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error updating HistoricalJob for ID {historicalJobId}", historicalJobId);
            }
            return saveResult > 0;
        }
        public async Task<(bool IsValid, string ErrorMessage)> ValidateDmsCreationAsync(int historicalJobId, int currentUserId, CancellationToken ct)
        {
            var historicalJob = await _wcEdmsContext.HistoricalJobs
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HistoricalJobId == historicalJobId, ct);

            if (historicalJob == null)
                return (false, "Selected job not found in historical records.");

            if (string.IsNullOrEmpty(historicalJob.EpId) || string.IsNullOrEmpty(historicalJob.ElId))
                return (false, "Ep and El ids must be present in historical job.");

            var historicalJobEmployeeIds = new List<string> { historicalJob.EpId, historicalJob.ElId };
            var users = await _wcEdmsContext.Users.Where(u => historicalJobEmployeeIds.Contains(u.EmployeeId) && u.UserId == currentUserId).ToListAsync(ct);

            if (!users.Any())
                return (false, "Only EP and EL can create DMS for this job.");

            if (!string.Equals(historicalJob.Erpstatus, "Open", StringComparison.OrdinalIgnoreCase))
                return (false, "DMS can only be created when ERP status is Open.");

            return (true, string.Empty);
        }

        public async Task<List<string>> GetRnQEmailsAsync(int jobId, CancellationToken ct)
        {

            var buId = await _wcEdmsContext.Jobs
                .Where(j => j.JobId == jobId)
                .Select(j => j.BusinessUnitId)
                .FirstOrDefaultAsync(ct);

            if (buId == 0)
                return new List<string>();


            var rnqEmails = await _wcEdmsContext.UserRoles
               .Include(ur => ur.User)
               .Where(ur =>
                   ur.BusinessUnitId == buId &&
                   ur.IsActive &&
                   ur.RoleId == (int)Roles.RiskAndQualityPillarLeader
               )
               .Select(ur => ur.User.Email)
               .Where(email => !string.IsNullOrEmpty(email))
               .Distinct()
               .ToListAsync(ct);

            return rnqEmails;
        }

        public async Task<bool> CreateSupplementSectionAsync(JobSectionMapping jobSectionMapping, CancellationToken ct)
        {
            await _wcEdmsContext.JobSectionMappings.AddAsync(jobSectionMapping, ct);
            await _wcEdmsContext.SaveChangesAsync(ct);

            return true;
        }

        public async Task<(List<string> Ep, List<string> El, List<string> Eqr)>GetJobRoleEmailsAsync(int jobId, CancellationToken ct)
        {
            if (jobId <= 0)
                return (new List<string>(), new List<string>(), new List<string>());

            // Fetch everything in ONE database hit
            var members = await _wcEdmsContext.JobMembers
                .Where(jm =>
                    jm.JobId == jobId &&
                    jm.IsActive)
                .Select(jm => new
                {
                    jm.RoleId,
                    Email = jm.User.Email
                })
                .Where(x => !string.IsNullOrEmpty(x.Email))
                .ToListAsync(ct);

            // Group in memory (fast)
            var ep = members
                .Where(m => m.RoleId == (int)Roles.EngagementPartner)
                .Select(m => m.Email)
                .Distinct()
                .ToList();

            var el = members
                .Where(m => m.RoleId == (int)Roles.EngagementLeader)
                .Select(m => m.Email)
                .Distinct()
                .ToList();

            var eqr = members
                .Where(m => m.RoleId == (int)Roles.EngagementQualityReviewer)
                .Select(m => m.Email)
                .Distinct()
                .ToList();

            return (ep, el, eqr);
        }

        public async Task<int> GetBusinessUnitIdByNameAsync(string? buName, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(buName))
                return 0;

            return await _wcEdmsContext.BusinessUnits
                .Where(b => b.Name.Trim().ToLower() == buName.Trim().ToLower())
                .Select(b => b.BusinessUnitId)
                .FirstOrDefaultAsync(cancellationToken);
        }


        public async Task<bool> DeleteCommentAsync(int jobId, int sectionId, int commentId, int loggedInUserId, CancellationToken ct)
        {
            // User can delete it's own comment
            var commentExists = await _wcEdmsContext.Comments.AnyAsync(c =>
            c.CommentId == commentId &&
            c.JobId == jobId &&
            c.SectionId == sectionId &&
            c.CreatedBy == loggedInUserId &&
            c.IsActive, ct);

            if (!commentExists)
                return false;

            await _wcEdmsContext.Comments
                .Where(c =>
                    c.JobId == jobId &&
                    c.SectionId == sectionId &&
                    c.IsActive &&
                    (
                        (c.CommentId == commentId && c.CreatedBy == loggedInUserId) ||
                        c.ParentCommentId == commentId
                    ))
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(c => c.IsActive, false)
                    .SetProperty(c => c.UpdatedAt, DateTime.Now), ct);

            return true;
        }


        public async Task<bool> EditCommentAsync( EditCommentRequestDto request, CancellationToken ct)
        {
            if (request.Items == null || request.Items.Count == 0)
                return false;

            var commentIds = request.Items
                .Where(i => !string.IsNullOrWhiteSpace(i.CommentText))
                .Select(i => i.CommentId)
                .ToList();

            if (commentIds.Count == 0)
                return false;

            var comments = await _wcEdmsContext.Comments
                .Where(c =>
                    c.JobId == request.JobId &&
                    c.SectionId == request.SectionId &&
                    c.IsActive &&
                    c.CreatedBy == request.LoggedInUserId &&   
                    commentIds.Contains(c.CommentId))
                .ToListAsync(ct);

            if (comments.Count == 0)
                return false;

            foreach (var comment in comments)
            {
                var item = request.Items.First(i => i.CommentId == comment.CommentId);

                comment.CommentText = item.CommentText;
                comment.IsEdited = true;
                comment.UpdatedAt = DateTime.Now;
                _wcEdmsContext.Entry(comment).Property(e => e.CommentText).IsModified = true;
                _wcEdmsContext.Entry(comment).Property(e => e.IsEdited).IsModified = true;
                _wcEdmsContext.Entry(comment).Property(e => e.UpdatedAt).IsModified = true;
            }

            await _wcEdmsContext.SaveChangesAsync(ct);
            return true;
        }


        public async Task<bool> SaveReopenDecisionEmail(int jobId, DateTime Expiry, string encryptedToken, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(encryptedToken))
            {
                _logger.LogWarning("Encrypted token is null or empty for JobId {JobId}", jobId);
                return false;
            }
            var meta = new ReOpenDecisionEmail
            {
                JobId = jobId,
                Expiry = Expiry,
                EncryptedToken = encryptedToken
            };

            try
            {
                await _wcEdmsContext.ReOpenDecisionEmails.AddAsync(meta, ct);
                var result = await _wcEdmsContext.SaveChangesAsync(ct);
                _logger.LogInformation("Re-open decision email saved for JobId {JobId} with result {Result}", jobId, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while saving re-open decision email");
                return false;
            }

            return true;
        }

        public async Task<string> GetReOpenDecisionToken(string encryptedToken, CancellationToken ct)
        {
              var token = await _wcEdmsContext.ReOpenDecisionEmails
                .Where(r => r.EncryptedToken == encryptedToken)
                .Select(r => r.EncryptedToken)
                .FirstOrDefaultAsync(ct);
            _logger.LogInformation("Fetched re-open decision token for encrypted token {EncryptedToken}", encryptedToken);
            return token ?? string.Empty;
        }

        public async Task<bool> DeleteReOpenDecisionToken(int jobId, CancellationToken ct)
        {
            try
            {
                if(jobId <= 0)
                {
                    _logger.LogWarning("Invalid JobId {JobId} provided for deleting re-open decision tokens", jobId);
                    return false;
                }
                var records = await _wcEdmsContext.ReOpenDecisionEmails
                    .Where(r => r.JobId == jobId)
                    .ToListAsync(ct);
                if (records == null || records.Count == 0)
                {
                    return false;
                }
                _wcEdmsContext.ReOpenDecisionEmails.RemoveRange(records);
                var result = await _wcEdmsContext.SaveChangesAsync(ct);
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting re-open decision tokens");
                return false;
            }

        }


    }
}



