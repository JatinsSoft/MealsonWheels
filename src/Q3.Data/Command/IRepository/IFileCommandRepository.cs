using WC.Data.Command.Entities;

namespace WC.Data.Command.IRepository
{
    public interface IFileCommandRepository
    {
        Task<bool> SaveUploadedDocumentDetails(List<Document> documents, CancellationToken ct);
        Task<bool> SoftDeleteDocument(int documentId, int deletedByUser, CancellationToken ct);

    }
}
