using WC.Data.Query.Entities;

namespace WC.Data.Query.IRepository
{
    public interface IFileQueryRepository
    {
        Task<string> GetFilePathForUpload(int jobId, int sectionId, int? subsectionId, CancellationToken ct);
        Task<string> GetRelativeFilePathByDocumentId(int documentId, CancellationToken ct);
        Task<List<Document>> GetAllDocumentsBySectionAndSubsectionId(int jobId, int sectionId, int? subsectionId, CancellationToken ct);
        Task<Document?> GetDocumentById(int documentId, CancellationToken ct);
    }
}
