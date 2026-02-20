using Microsoft.EntityFrameworkCore;
using WC.Data.Command.EFContext;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;

using static WC.Data.Shared.Constants.AppConstants;

namespace WC.Data.Command.Repository
{
    public class FileCommandRepository : IFileCommandRepository
    {
        private readonly WcEdmsCommandContext _context;
        private readonly IJobCommandRepository _jobCommandRepository;
        
        public FileCommandRepository(WcEdmsCommandContext context, IJobCommandRepository jobCommandRepository)
        {
            _context = context;
            _jobCommandRepository = jobCommandRepository;
        }

        public async Task<bool> SaveUploadedDocumentDetails(List<Document> documents, CancellationToken ct)
        {
            await _context.Documents.AddRangeAsync(documents, ct);
            var res = await _context.SaveChangesAsync(ct);

            /*
             * AuitLog log can be saved here for document upload action
             */
            await _jobCommandRepository.DeactivateSignOffsAsync(documents.First().JobId, documents.First().SectionId, ct);

            return res > NumberConstants.Zero;
        }

        public async Task<bool> SoftDeleteDocument(int documentId, int deletedByUser, CancellationToken ct)
        {
            bool res = false;
            var documentDetails = await _context.Documents.AsTracking().FirstOrDefaultAsync(x => x.DocumentId == documentId);
            if (documentDetails != null) 
            {
                documentDetails.IsDeleted = true;
                documentDetails.DeletedAt = DateTime.Now;
                documentDetails.DeletedBy = deletedByUser;

                res = await _context.SaveChangesAsync(ct) > NumberConstants.Zero;

                await _jobCommandRepository.DeactivateSignOffsAsync(documentDetails.JobId, documentDetails.SectionId, ct);
            }

            return res;
        }


    }
}
