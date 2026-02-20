using Microsoft.EntityFrameworkCore;

using WC.Data.Query.Dto.Job;
using WC.Data.Query.EFContext;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;
using WC.Data.Shared.Enums;
using WC.Data.Shared.Extensions;

namespace WC.Data.Query.Repository
{
    public class JobQueryRepository : IJobQueryRepository
    {
        private readonly WcEdmsQueriesContext _wcEdmsContext;
        private readonly List<int> nonMandatorySectionList = new List<int> {  (int)SectionEnums.Consultation,
            (int)SectionEnums.ManagementRepresentation, (int)SectionEnums.HardFiles };

        public JobQueryRepository(WcEdmsQueriesContext dbContext) => _wcEdmsContext = dbContext;

        public async Task<JobCodeDetailsDto> GetJobCodeDetails(int jobId, CancellationToken cancellationToken)
        {

            var jobCodeDetails = await (
               from job in _wcEdmsContext.Jobs
               join bu in _wcEdmsContext.BusinessUnits on job.BusinessUnitId equals bu.BusinessUnitId
               join st in _wcEdmsContext.JobStatuses on job.Status equals st.JobStatusId
               join dms in _wcEdmsContext.Dmsrepositories on job.JobId equals dms.JobId into dmsGroup
               from dms in dmsGroup.OrderByDescending(x => x.CreatedAt).Take(1).DefaultIfEmpty()

                   // Join JobMembers for EP and EL roles
               join jm_ep in _wcEdmsContext.JobMembers
                   .Where(jm => jm.RoleId == 1 && jm.IsActive == true)
                   on job.JobId equals jm_ep.JobId into epGroup
               from jm_ep in epGroup.DefaultIfEmpty()
               join user_ep in _wcEdmsContext.Users on jm_ep.UserId equals user_ep.UserId into epUserGroup
               from user_ep in epUserGroup.DefaultIfEmpty()

               join jm_el in _wcEdmsContext.JobMembers
                   .Where(jm => jm.RoleId == 2 && jm.IsActive == true)
                   on job.JobId equals jm_el.JobId into elGroup
               from jm_el in elGroup.DefaultIfEmpty()
               join user_el in _wcEdmsContext.Users on jm_el.UserId equals user_el.UserId into elUserGroup
               from user_el in elUserGroup.DefaultIfEmpty()

               join jm_eqr in _wcEdmsContext.JobMembers
                   .Where(jm => jm.RoleId == 4 && jm.IsActive == true)
                   on job.JobId equals jm_eqr.JobId into eqrGroup
               from jm_eqr in eqrGroup.DefaultIfEmpty()


               where job.JobId == jobId
               select new JobCodeDetailsDto
               {
                   JobCode = job.JobCode,
                   ProjectName = job.JobName,
                   ClientName = job.ClientName,
                   BusinessUnitId = job.BusinessUnitId,
                   BusinessUnitName = bu.Name,
                   Status = st.JobStatusName,
                   Solution = job.Solution,
                   BudgetHrs = job.BudgetedHours.GetValueOrDefault(),
                   ActualHours = job.ActualHours.GetValueOrDefault(),
                   EngagementPartner = user_ep != null
                       ? user_ep.FirstName + " " + user_ep.LastName
                       : string.Empty,
                   EngagementLeader = user_el != null
                       ? user_el.FirstName + " " + user_el.LastName
                       : string.Empty,
                   AssessmentId = dms.Dmsnumber,
                   HasEqr = jm_eqr != null,
                   IsReopened = job.IsReopened
               }).FirstOrDefaultAsync(cancellationToken);

            return jobCodeDetails;

        }

        public async Task<List<GetCommentDto>> GetJobComments(int jobId, int sectionId,int loggedInUserId, CancellationToken cancellationToken)
        {

            var commentsList = await _wcEdmsContext.Comments
                .Where(c => c.JobId == jobId && c.SectionId == sectionId && c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(cancellationToken);

            var result = new List<GetCommentDto>();

            for (int i = 0; i < commentsList.Count; i++)
            {
                var c = commentsList[i];
                var userFullName = _wcEdmsContext.Users
                                    .Where(u => u.UserId == c.CreatedBy)
                                    .Select(u => (u.FirstName + " " + u.LastName))
                                    .FirstOrDefault() ?? $"User {c.CreatedBy}";


                var designation = (from jm in _wcEdmsContext.JobMembers
                                   join r in _wcEdmsContext.Roles on jm.RoleId equals r.RoleId
                                   where jm.JobId == c.JobId && jm.UserId == c.CreatedBy
                                   select r.RoleName
                                   ).FirstOrDefault() ?? "Unknown Role";

                var isOwner = c.CreatedBy == loggedInUserId;

                result.Add(new GetCommentDto
                {
                    CommentId = c.CommentId,
                    JobId = c.JobId,
                    SectionId = c.SectionId,
                    ParentCommentId = c.ParentCommentId,
                    CommentText = c.CommentText ?? string.Empty,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    IsResolved = c.IsResolved,
                    CommentedBy = userFullName,
                    Designation = designation,
                    IsEdited= c.IsEdited,
                    CanEditComment = isOwner && c.ParentCommentId == null,
                    CanEditReply = isOwner && c.ParentCommentId != null
                });
            }

            return result;
        }


        public async Task<ViewDocumentDetailsResponseDto?> GetDocumentDetailsAsync(int jobId, int sectionId, int? subsectionId, CancellationToken cancellationToken)
        {
            var section = await _wcEdmsContext.DocumentSections
                 .Where(s => s.SectionId == sectionId)
                 .Select(s => new { s.SectionName })
                 .FirstOrDefaultAsync(cancellationToken);
            // latest reopen Request
            var lastReopenRequest = await _wcEdmsContext.JobReopenRequests
                .Where(r => r.JobId == jobId && r.JobReopenActionTypeId == (int)JobReopenActionTypeEnum.RequestApproved)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            DateTime? lastReopenTimestamp = lastReopenRequest?.CreatedAt;


            if (section == null)
                return null;

            var mapping = await _wcEdmsContext.JobSectionMappings
                .Where(m => m.JobId == jobId && m.SectionId == sectionId)
                .Select(m => m.Description)
                .FirstOrDefaultAsync(cancellationToken);

            var documents = await (from d in _wcEdmsContext.Documents
                                   join u in _wcEdmsContext.Users
                                       on d.UploadedBy equals u.UserId into userJoin
                                   from user in userJoin.DefaultIfEmpty()
                                   where d.JobId == jobId
                                         && d.SectionId == sectionId
                                         && (subsectionId == null || d.SubsectionId == subsectionId)
                                        && d.IsDeleted == false
                                   select new DocumentDetailsDto
                                   {
                                       DocumentId = d.DocumentId,
                                       JobId = d.JobId,
                                       SectionId = d.SectionId,
                                       SubsectionId = d.SubsectionId,
                                       IsLastReopenDocument = lastReopenTimestamp != null && d.UploadedAt < lastReopenTimestamp,
                                       Remark = d.Remark,
                                       FileName = d.FileName,
                                       UploadedBy = user != null ? user.FirstName : null,
                                       UploadedAt = d.UploadedAt
                                   }).OrderByDescending(x => x.DocumentId).ToListAsync(cancellationToken);


            var signOffs = await _wcEdmsContext.DeliverableInterimSectionSignOffs
                   .Where(s => s.JobId == jobId && s.SectionId == sectionId && s.IsActive)
                   .ToListAsync(cancellationToken);

            var allSignedByUsers = signOffs.Select(x => x.SignedBy).ToList();
            var userDetails = await _wcEdmsContext.Users.Where(u => allSignedByUsers.Contains(u.UserId)).ToListAsync(cancellationToken);

            signOffs.GroupBy(x => x.DocumentId).ToList().ForEach(groupedSignOffs =>
            {
                var currentDocument = documents.Find(x => x.DocumentId == groupedSignOffs.Key);


                if (currentDocument == null)
                    return;

                currentDocument.SignOffDetails = new SignOffDetailsDto();

                groupedSignOffs.ToList().ForEach(x =>
                {
                    var user = userDetails.Find(u => u.UserId == x.SignedBy);
                    var role = ((Roles)x.RoleId).GetDescription();

                    var person = new SignerInfoDto
                    {
                        Name = user?.Name ?? string.Empty,
                        Email = user?.Email ?? string.Empty,
                        SignedAt = x.SignedAt,
                        Designation = role
                    };

                    switch (x.RoleId)
                    {
                        case 1:
                            currentDocument.EpSignOff = true;
                            currentDocument.SignOffDetails.Ep = person;
                            break;
                        case 2:
                            currentDocument.ElSignOff = true;
                            currentDocument.SignOffDetails.El = person;
                            break;
                        case 4:
                            currentDocument.EqrSignOff = true;
                            currentDocument.SignOffDetails.Eqr = person;
                            break;
                    }
                });

            });

            return new ViewDocumentDetailsResponseDto
            {
                SectionDescription = section.SectionName,
                Description = mapping,
                Documents = documents
            };
        }


        public async Task<GetSignOffDetailsResponseDto?> GetSignOffDetailsAsync(int jobId, int sectionId, string type, CancellationToken ct)
        {
            bool isSupplement = type.Equals("supplement", StringComparison.OrdinalIgnoreCase);

            bool hasUnresolvedComments = false;

            if (!isSupplement)
            {
                hasUnresolvedComments = await _wcEdmsContext.Comments
                    .AnyAsync(c => c.JobId == jobId
                     && c.SectionId == sectionId
                     && (c.IsResolved != true));
            }

            //  Check if supplement section has documents
            bool hasSupplementDocument = false;

            if (isSupplement)
            {
                hasSupplementDocument = await _wcEdmsContext.Documents
                    .AnyAsync(d => d.JobId == jobId
                                && d.SectionId == sectionId
                                && d.IsDeleted== false,
                              ct);
            }

            var response = new GetSignOffDetailsResponseDto
            {
                JobId = jobId,
                SectionId = sectionId,
                SignOffDetails = new SignOffDetailsDto()
            };

            var signOffQuery = _wcEdmsContext.SignOffs
                .Include(x => x.SignedByNavigation)
                .Include(x => x.Role)
                .Where(x => x.JobId == jobId && x.SectionId == sectionId && x.Type != null && x.IsActive && x.Type.ToLower() == type.ToLower())
                .Select(x => new SignOffRecordDto
                {
                    Name = x.SignedByNavigation.Name,
                    Email = x.SignedByNavigation.Email,
                    SignedAt = x.SignedAt,
                    RoleName = x.Role.RoleName,
                    Type = x.Type
                });

            var allSignOffs = await signOffQuery.ToListAsync(ct);

            MapSignOffDetails(allSignOffs, hasUnresolvedComments, response, isSupplement);

            //  Add flag to the response
            if (isSupplement)
            {
                response.IsCompleteForSupplementSection = hasSupplementDocument;
            }
            return response;
        }


        private void MapSignOffDetails(IEnumerable<SignOffRecordDto> signOffData, bool hasUnresolvedComments, GetSignOffDetailsResponseDto response, bool isSupplement)
        {
            bool canSignOff = isSupplement ? true : !hasUnresolvedComments;
            foreach (var record in signOffData)
            {
                var signerInfo = new SignerInfoDto
                {
                    Name = record.Name,
                    Email = record.Email,
                    SignedAt = record.SignedAt,
                    Designation = record.RoleName
                };

                var roleName = record.RoleName.ToLowerInvariant();

                if (roleName.Contains("ep"))
                {
                    response.EpSignOff = canSignOff;
                    response.SignOffDetails.Ep = signerInfo;
                }
                else if (roleName.Contains("el"))
                {
                    response.ElSignOff = canSignOff;
                    response.SignOffDetails.El = signerInfo;
                }
                else if (roleName.Contains("eqr"))
                {
                    response.EqrSignOff = canSignOff;
                    response.SignOffDetails.Eqr = signerInfo;
                }
            }
        }

        public async Task<FinalDeclarationStatusCheckResponseDto> GetFinalDeclarationStatusAsync(int jobId,int loggedInUserId,int userRoleId, CancellationToken ct)
        {
            var response = new FinalDeclarationStatusCheckResponseDto();

            bool jobHasEqr = await _wcEdmsContext.JobMembers
                .AnyAsync(jm => jm.JobId == jobId && jm.RoleId == (int)Roles.EngagementQualityReviewer && jm.IsActive);

            var sectionMappings = await _wcEdmsContext.JobSectionMappings
               .Include(j => j.Section)
               .Where(j => j.JobId == jobId && j.Section.IsActive)
               .OrderBy(j => j.SectionId)
               .ToListAsync(ct);

            var documentsBySection = await _wcEdmsContext.Documents
                 .Where(d => d.JobId == jobId && d.IsDeleted == false)
                 .GroupBy(d => d.SectionId)
                 .Select(g => new { SectionId = g.Key, HasDocument = g.Any() })
                 .ToDictionaryAsync(g => g.SectionId, g => g.HasDocument, ct);

            var commentsList = await _wcEdmsContext.Comments
                .Where(c => c.JobId == jobId && c.IsActive)
                .ToListAsync(ct);

            var commentsBySection = commentsList
                .GroupBy(c => c.SectionId)
                .ToDictionary(
                    g => g.Key,
                    g => g.All(c => c.IsResolved.GetValueOrDefault())
                );


            var allSignOffs = await _wcEdmsContext.SignOffs
                .Where(s => s.JobId == jobId && s.IsActive)
                .Include(s => s.Role)
                .Select(s => new SignOffRawDto
                {
                    SectionId = s.SectionId,
                    Type = s.Type,
                    Name = s.SignedByNavigation.FirstName + " " + s.SignedByNavigation.LastName,
                    Email = s.SignedByNavigation.Email,
                    SignedAt = s.SignedAt,
                    RoleName = s.Role.RoleName
                })
                .ToListAsync(ct);

            foreach (var section in sectionMappings)
            {

                var sectionDto = MapSection(section, documentsBySection, commentsBySection, allSignOffs, commentsList.Where(x => x.SectionId == section.SectionId).ToList(), jobHasEqr);
                // Added DELIVERABLE INTERIM section
                if (sectionDto != null)
                {
                    if (section.SectionId == (int)SectionEnums.Deliverables)
                    {
                        // Get all deliverable documents
                        var deliverableDocIds = _wcEdmsContext.Documents
                          .Where(d => d.JobId == jobId
                                      && d.SectionId == section.SectionId
                                      && d.IsDeleted != true).Select(d => d.DocumentId)
                                                .ToList();
                        // 1️ IsComplete (for logged-in user) → FE button enable
                        var loggedInUserSignoffs = _wcEdmsContext.DeliverableInterimSectionSignOffs
                            .Where(s => s.JobId == jobId
                                        && s.SectionId == section.SectionId
                                        && s.IsActive
                                        && s.SignedBy == loggedInUserId && s.RoleId== userRoleId)
                            .Select(s => s.DocumentId)
                            .ToList();

                        sectionDto.IsComplete = deliverableDocIds.All(docId => loggedInUserSignoffs.Contains(docId));

                        // NEW: Deliverables should not be considered complete if there are no docs AND no comments
                        var sectionComments = commentsList.Where(c => c.SectionId == section.SectionId).ToList();
                        if (!deliverableDocIds.Any() && !sectionComments.Any())
                        {
                            sectionDto.IsComplete = false;
                        }
                        // 2️ IsSectionCompleteForFinalDeclaration → all roles signed all documents
                        var requiredRoleIds = new List<int> { (int)Roles.EngagementPartner, (int)Roles.EngagementLeader };
                        if (jobHasEqr) requiredRoleIds.Add((int)Roles.EngagementQualityReviewer);

                        bool allDocsSignedByAllRoles = requiredRoleIds.All(roleId =>
                        {
                            var signedDocIds = _wcEdmsContext.DeliverableInterimSectionSignOffs
                                .Where(s => s.JobId == jobId
                                            && s.SectionId == section.SectionId
                                            && s.IsActive
                                            && s.RoleId == roleId)
                                .Select(s => s.DocumentId)
                                .Distinct()
                                .ToList();

                            return signedDocIds.OrderBy(id => id)
                                               .SequenceEqual(deliverableDocIds.OrderBy(id => id));
                        });

                        bool epSigned = sectionDto.EpSignOff;
                        bool elSigned = sectionDto.ElSignOff;
                        bool eqrSigned = sectionDto.EqrSignOff;

                        // Section-level Required Signoffs
                        bool sectionLevelSignOffValid;

                        if (jobHasEqr)
                        {
                            // EP + EL + EQR must sign
                            sectionLevelSignOffValid = epSigned && elSigned && eqrSigned;
                        }
                        else
                        {
                            // Only EP + EL needed
                            sectionLevelSignOffValid = epSigned && elSigned;
                        }
                        sectionDto.IsSectionCompleteForFinalDeclaration = allDocsSignedByAllRoles && sectionLevelSignOffValid;

                        // QRMG and RNQ IsComplete
                        if (userRoleId == (int)Roles.RiskAndQualityPillarLeader || userRoleId == (int)Roles.QualityRiskManagementGroupLeader)
                        {
                            if (jobHasEqr)
                            {
                                sectionDto.IsComplete = epSigned && elSigned && eqrSigned;
                            }
                            else
                            {
                                sectionDto.IsComplete = epSigned && elSigned;
                            }
                        }


                        if (!deliverableDocIds.Any() && sectionComments.Any() && sectionComments.All(c => c.IsResolved == true))
                        {
                            sectionDto.IsComplete = false;
                        }
                    }

                    // ---------------------------DELIVERABLE END


                    response.Sections.Add(sectionDto);
                }
            }

            var jobDetails = await _wcEdmsContext.Jobs.FirstOrDefaultAsync(j => j.JobId == jobId);

            // For skipping EQR section
            response.CanSignFinalDeclaration = response.Sections
                    .Where(s => jobHasEqr || s.SectionId != (int)SectionEnums.EngagementQualityReview)
                    .All(s => s.IsSectionCompleteForFinalDeclaration== true);

            response.DraftDeliverableDate = jobDetails?.DraftDeliverableDate;
            response.FinalDeliverableDate = jobDetails?.FinalDeliverableDate;

            return response;
        }


        private SectionValidationStatusDto MapSection(JobSectionMapping sectionMapping, Dictionary<int, bool> documentsBySection, Dictionary<int, bool> commentsBySection, List<SignOffRawDto> allSignOffs, List<Comment> sectionComments, bool jobHasEqr)
        {
            // Ignore supplement section completely for final declaration
            if (sectionMapping.SectionId == (int)SectionEnums.Supplement)
                return null;

            bool isEqrSection = sectionMapping.Section.SectionId == (int)SectionEnums.EngagementQualityReview;

            if (isEqrSection && !jobHasEqr)
                return null; // completely ignore this section in Final Declaration

            var sectionDto = new SectionValidationStatusDto
            {
                SignOffDetails = new SignOffDetailsDto()
            };

            bool hasDocument = documentsBySection.TryGetValue(sectionMapping.SectionId, out var doc) && doc;


            bool allCommentsResolved = sectionMapping.SectionId == 1
                ? false
                : (commentsBySection.TryGetValue(sectionMapping.SectionId, out var resolved) && resolved);

            var sectionSignOffs = allSignOffs
                .Where(x => x.SectionId == sectionMapping.SectionId)
                .Select(x => new SignOffRecordDto
                {
                    Name = x.Name,
                    Email = x.Email,
                    SignedAt = x.SignedAt,
                    RoleName = x.RoleName,
                    Type = x.Type
                })
                .ToList();


            sectionDto.AllCommentsResolved = sectionComments.Any() ? allCommentsResolved : true;
            MapSignOffDataToSection(sectionDto, sectionSignOffs);

            bool isSignOffRequired = false;
            bool IsCompleteForFinalSignOff = false;
            bool hasPreEngagementDocument = false;

            if (sectionMapping.SectionId == (int)SectionEnums.PreEngagementExecution)
            {
                // Section 1 doc validation
                var preEngagementSubsectionIds = new List<int>
                    {
                        (int)PreEngagementSubsectionEnums.RCC,
                        (int)PreEngagementSubsectionEnums.ClientAcceptanceForm,
                        (int)PreEngagementSubsectionEnums.EngagementAcceptanceForm,
                        (int)PreEngagementSubsectionEnums.EngagementLetterContracts
                    };

                var docsInSection1 = _wcEdmsContext.Documents
                    .Where(d => d.JobId == sectionMapping.JobId
                                && d.SectionId == (int)SectionEnums.PreEngagementExecution
                                && d.IsDeleted == false
                                && d.SubsectionId != null)
                    .Select(d => d.SubsectionId.Value)
                    .ToList();

                // TRUE only if all 4 subsections have docs
                hasPreEngagementDocument = preEngagementSubsectionIds.All(requiredId => docsInSection1.Contains(requiredId));
             
                sectionDto.IsSectionCompleteForFinalDeclaration = hasPreEngagementDocument;

               
                IsCompleteForFinalSignOff = hasPreEngagementDocument
                                            && sectionDto.EpSignOff
                                            && sectionDto.ElSignOff
                                            && (!jobHasEqr || sectionDto.EqrSignOff);

                sectionDto.IsSectionCompleteForFinalDeclaration = IsCompleteForFinalSignOff;

            }
            else if (nonMandatorySectionList.Contains(sectionMapping.SectionId))
            {
                if (!hasDocument && !sectionComments.Any()) // if section does not contain any doc or comment, then we don't check signoffs
                {
                    //section is considered completed and signoffs are non mandatory
                    IsCompleteForFinalSignOff = sectionDto.EpSignOff;
                    isSignOffRequired = false;
                }
                else  // we check all signoffs along with resolved comments and atleast 1 doc
                {
                    IsCompleteForFinalSignOff = jobHasEqr ? sectionDto.EqrSignOff && sectionDto.EpSignOff && sectionDto.ElSignOff : sectionDto.EpSignOff && sectionDto.ElSignOff;
                    isSignOffRequired = hasDocument && sectionDto.AllCommentsResolved;
                }
            }
            else
            {
                IsCompleteForFinalSignOff = jobHasEqr ? sectionDto.EqrSignOff && sectionDto.EpSignOff && sectionDto.ElSignOff : sectionDto.EpSignOff && sectionDto.ElSignOff;
                isSignOffRequired = sectionComments.Any() ? hasDocument && sectionDto.AllCommentsResolved : hasDocument;
            }

            sectionDto.SectionId = sectionMapping.SectionId;
            sectionDto.SectionName = sectionMapping.Section.SectionName;
            sectionDto.HasDocument = hasDocument;
            sectionDto.HasComment = sectionComments.Any();
            bool isApplicableSection = nonMandatorySectionList.Contains(sectionMapping.SectionId);
            // Only set IsComplete for non-Deliverables sections
            if (sectionMapping.SectionId != (int)SectionEnums.Deliverables)
            {
             
                sectionDto.IsComplete = sectionMapping.SectionId == 1 ? hasPreEngagementDocument : (hasDocument && sectionDto.AllCommentsResolved);//flag to control whether FE signoff will be enabled(true) or not

                // NEW LOGIC:
                // If NO documents BUT comments exist AND all are resolved → mark complete


                if (isApplicableSection)
                {
                    if (hasDocument || (sectionComments.Any() && sectionDto.AllCommentsResolved))
                    {
                        sectionDto.IsComplete = true;
                    }
                }
            }

            // NEW RULE: For Applicable sections if section is empty → only EP sign - off required

            bool isEmptySection = !hasDocument && !sectionComments.Any();

            if (isApplicableSection && isEmptySection)
            {
                sectionDto.IsComplete = true;
            }

            // If no EQR:
            //   - For empty applicable sections → only EP matters
            //   - For other sections → EP + EL
            //if (isApplicableSection && isEmptySection)
            //{
            //    // For applicable sections that are empty, only EP signoff matters
            //    sectionDto.IsSectionCompleteForFinalDeclaration = sectionDto.EpSignOff == true;
            //}
            //else
            //{
            //    // Normal logic
            //    sectionDto.IsSectionCompleteForFinalDeclaration = jobHasEqr
            //        ? IsCompleteForFinalSignOff          // EQR + EP + EL + docs + comments
            //        : (sectionDto.EpSignOff == true && sectionDto.ElSignOff == true);  // no EQR, require EP + EL
            //}
            //if(sectionMapping.SectionId == (int)SectionEnums.PreEngagementExecution)
            //  {
            //      sectionDto.IsSectionCompleteForFinalDeclaration = hasDocument;
            //  }

            sectionDto.IsSectionCompleteForFinalDeclaration = IsCompleteForFinalSignOff;

            return sectionDto;
        }


        private void MapSignOffDataToSection(SectionValidationStatusDto section, IEnumerable<SignOffRecordDto> signOffData)
        {
            var signOffDetails = new SignOffDetailsDto();

            bool blockSignOff = !section.AllCommentsResolved;

            foreach (var record in signOffData)
            {
                var signerInfo = new SignerInfoDto
                {
                    Name = record.Name,
                    Email = record.Email,
                    SignedAt = record.SignedAt,
                    Designation = record.RoleName
                };

                var roleName = record.RoleName.ToLowerInvariant();

                if (roleName.Contains("ep"))
                {
                    section.EpSignOff = !blockSignOff;
                    if (!blockSignOff)
                        signOffDetails.Ep = signerInfo;
                }
                else if (roleName.Contains("el"))
                {
                    section.ElSignOff = !blockSignOff;
                    if (!blockSignOff)
                        signOffDetails.El = signerInfo;
                }
                else if (roleName.Contains("eqr"))
                {
                    section.EqrSignOff = !blockSignOff;
                    if (!blockSignOff)
                        signOffDetails.Eqr = signerInfo;
                }
            }

            section.SignOffDetails = signOffDetails;
        }

        public Task<List<string>> GetSubSectionNames(CancellationToken cancellationToken)
        {
            return _wcEdmsContext.DocumentSubsections
                .Select(s => s.RelativeUrlForUpload)
                .ToListAsync(cancellationToken);
        }



        public async Task<List<GetClientResponseDto>> GetAllClientsAsync(CancellationToken cancellationToken)
        {
            var clients = await _wcEdmsContext.HistoricalJobs
                .AsNoTracking()
                .Where(j => !string.IsNullOrEmpty(j.ClientName))
                .GroupBy(j => j.ClientName)
                .Select(g => new GetClientResponseDto
                {
                    JobId = g.Min(x => x.HistoricalJobId),
                    ClientName = g.Key
                })
                .OrderBy(c => c.ClientName)
                .ToListAsync(cancellationToken);

            return clients;
        }
        public async Task<List<GetJobCodeDto>> GetJobCodesByClientAsync(string clientName, int loggedinUserId, int loggedInUserRoleId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(clientName))
                return new List<GetJobCodeDto>();

            var clientLower = clientName.Trim().ToLower();
            var loggedInUser = await _wcEdmsContext.Users.FirstAsync(x => x.UserId == loggedinUserId, cancellationToken);

            var query = _wcEdmsContext.HistoricalJobs
                          .Where(h => !string.IsNullOrEmpty(h.ClientName)
                                   && h.ClientName.ToLower() == clientLower
                                   && !h.IsDmsCreated);
            var employeeIdString = loggedInUser.EmployeeId.ToString();

            if (loggedInUserRoleId == (int)Roles.EngagementPartner)
            {
                query = query.Where(h => h.EpId == employeeIdString);
            }
            else if (loggedInUserRoleId == (int)Roles.EngagementLeader)
            {
                query = query.Where(h => h.ElId == employeeIdString);
            }
            else
            {
                return new List<GetJobCodeDto>();
            }

            return await query
               .Select(h => new GetJobCodeDto
               {
                   JobId = h.HistoricalJobId,
                   JobCode = h.JobCode,
                   JobName = h.JobName,
                   IsHistorical = true
               })
               .OrderBy(x => x.JobCode)
               .ToListAsync(cancellationToken);

        }

        public async Task<List<Job>> GetAllJobs(CancellationToken cancellationToken)
        {
            var jobs = await _wcEdmsContext.Jobs.AsNoTracking().ToListAsync(cancellationToken);
            return jobs;
        }

        public async Task<List<RoleInformationDto>> GetHistoricalRoles(string erpEmployeeId, CancellationToken ct)
        {
            List<RoleInformationDto> historicalJobRoles = new List<RoleInformationDto>();

            var historicalJobsForUser = await _wcEdmsContext.HistoricalJobs.Where(j => !j.IsDmsCreated && (j.EpId != null && j.EpId.ToLower() == erpEmployeeId) || (j.ElId != null && j.ElId.ToLower() == erpEmployeeId) || (j.EqrId != null && j.EqrId.ToLower() == erpEmployeeId)).ToListAsync(ct);

            historicalJobsForUser.ForEach(j =>
            {
                if (j.EpId != null && j.EpId.Equals(erpEmployeeId, StringComparison.InvariantCultureIgnoreCase))
                {
                    historicalJobRoles.Add(new RoleInformationDto
                    {
                        RoleId = (int)Roles.EngagementPartner,
                        RoleMoniker = Roles.EngagementPartner.GetCategory(),
                        RoleName = Roles.EngagementPartner.GetDescription()
                    });

                }
                else if (j.ElId != null && j.ElId.Equals(erpEmployeeId, StringComparison.InvariantCultureIgnoreCase))
                {
                    historicalJobRoles.Add(new RoleInformationDto
                    {
                        RoleId = (int)Roles.EngagementLeader,
                        RoleMoniker = Roles.EngagementLeader.GetCategory(),
                        RoleName = Roles.EngagementLeader.GetDescription()
                    });
                }
                else
                {
                    historicalJobRoles.Add(new RoleInformationDto
                    {
                        RoleId = (int)Roles.EngagementQualityReviewer,
                        RoleMoniker = Roles.EngagementQualityReviewer.GetCategory(),
                        RoleName = Roles.EngagementQualityReviewer.GetDescription()
                    });
                }

            });

            return historicalJobRoles;
        }
    }
}

















