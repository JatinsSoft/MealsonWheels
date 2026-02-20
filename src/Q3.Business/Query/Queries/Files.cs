using MediatR;

using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class DownloadFileQuery : IRequest<ServiceOperationResult<string>>
    {
        public int DocumentId { get; set; }
    }

    public class DownloadAllFilesQuery : IRequest<ServiceOperationResult<MemoryStream>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
    }
}
