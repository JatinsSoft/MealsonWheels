using Microsoft.EntityFrameworkCore;

using System.Linq;
using System.Linq.Dynamic.Core;

using WC.Data.Query.EFContext;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;

using static WC.Data.Shared.Constants.AppConstants;

namespace WC.Data.Query.Repository
{
    public class FileQueryRepository : IFileQueryRepository
    {
        private readonly WcEdmsQueriesContext _wcEdmsContext;

        public FileQueryRepository(WcEdmsQueriesContext dbContext) => _wcEdmsContext = dbContext;

        public async Task<string> GetFilePathForUpload(int jobId, int sectionId, int? subsectionId, CancellationToken ct)
        {
            string fileUploadPath = string.Empty;
                
            var jobSectionMapping = await _wcEdmsContext.JobSectionMappings.FirstOrDefaultAsync(x => x.JobId == jobId && x.SectionId == sectionId);
            if (jobSectionMapping != null && !string.IsNullOrWhiteSpace(jobSectionMapping.RelativeUrlForUpload))
            {
                fileUploadPath = jobSectionMapping.RelativeUrlForUpload;

                //if subsection id has value, then we fetch subsection path
                if (subsectionId.HasValue && subsectionId.Value > NumberConstants.Zero)
                {
                    var subSectionDetails = await _wcEdmsContext.DocumentSubsections.FirstOrDefaultAsync(x => x.SectionId == sectionId && x.SubsectionId == subsectionId.Value);

                    fileUploadPath += subSectionDetails != null && !string.IsNullOrWhiteSpace(subSectionDetails.RelativeUrlForUpload) ? subSectionDetails.RelativeUrlForUpload : string.Empty;
                }
            }

            return fileUploadPath;
        }

        public async Task<string> GetRelativeFilePathByDocumentId(int documentId, CancellationToken ct)
        {
            var documentDetails = await _wcEdmsContext.Documents.FirstOrDefaultAsync(x => x.DocumentId == documentId);
            if (documentDetails != null) 
            { 
                return $"{documentDetails.RelativeFolderUrl}{documentDetails.FileName}" ?? string.Empty;
            }
            return string.Empty;
        }

        public async Task<List<Document>> GetAllDocumentsBySectionAndSubsectionId(int jobId, int sectionId, int? subsectionId, CancellationToken ct)
        {
            var documentsQuery = _wcEdmsContext.Documents.Where(x => x.JobId == jobId && x.SectionId == sectionId && (!x.IsDeleted.HasValue || !x.IsDeleted.Value));

            if (subsectionId.HasValue && subsectionId.Value > NumberConstants.Zero)
            {
                documentsQuery = documentsQuery.Where(x => x.SubsectionId.HasValue && x.SubsectionId.Value == subsectionId.Value);
            }

            return await documentsQuery.ToListAsync(ct);
        }

        public async Task<Document?> GetDocumentById(int documentId, CancellationToken ct)
        {
            return await _wcEdmsContext.Documents.FirstOrDefaultAsync(x => x.DocumentId == documentId, ct);
        }
    }
}
