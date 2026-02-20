using MediatR;

using System.IO.Compression;

using WC.Business.Query.IBusinessServices;
using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.OperationResult;

using static WC.Shared.Enums.Enum;

namespace WC.Business.Query.Handlers
{
    public class DownloadFileHandler : IRequestHandler<DownloadFileQuery, ServiceOperationResult<string>>
    {
        private readonly ISharePointService _service;
        private readonly IFileQueryRepository _fileQueryRepository;

        public DownloadFileHandler(ISharePointService service, IFileQueryRepository fileQueryRepository)
        {
            _service = service;
            _fileQueryRepository = fileQueryRepository;
        }

        public async Task<ServiceOperationResult<string>> Handle(DownloadFileQuery request, CancellationToken ct)
        {
            var filePath = await _fileQueryRepository.GetRelativeFilePathByDocumentId(request.DocumentId, ct);

            if (!string.IsNullOrEmpty(filePath))
            {
                var stream = await _service.DownloadFileAsync(filePath);

                if (stream == null)
                {
                    return ServiceOperationResult.CreateWithFailure<string>(FileOperations.FileNotFoundSharepoint.GetDescription());
                }

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Copy the entire stream content to a MemoryStream
                    stream.CopyTo(memoryStream);

                    // Get the byte array from the MemoryStream
                    byte[] byteArray = memoryStream.ToArray();

                    // Convert the byte array to a Base64 string
                    string base64String = Convert.ToBase64String(byteArray);

                    return ServiceOperationResult.CreateWithSuccess(base64String);
                }
            }

            return ServiceOperationResult.CreateWithFailure<string>(FileOperations.FilePathEmpty.GetDescription());
        }
    }

    public class DownloadAllFilesHandler : IRequestHandler<DownloadAllFilesQuery, ServiceOperationResult<MemoryStream>>
    {
        private readonly ISharePointService _service;
        private readonly IFileQueryRepository _fileQueryRepository;

        public DownloadAllFilesHandler(ISharePointService service, IFileQueryRepository fileQueryRepository)
        {
            _service = service;
            _fileQueryRepository = fileQueryRepository;
        }

        public async Task<ServiceOperationResult<MemoryStream>> Handle(DownloadAllFilesQuery request, CancellationToken ct)
        {
            var documents = await _fileQueryRepository.GetAllDocumentsBySectionAndSubsectionId(request.JobId, request.SectionId, request.SubsectionId, ct);

            using var zipStream = new MemoryStream();

            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
            {
                foreach (var document in documents)
                {
                    if (string.IsNullOrWhiteSpace(document.RelativeFolderUrl))
                        continue;

                    var stream = await _service.DownloadFileAsync($"{document.RelativeFolderUrl}{document.FileName}");

                    if (stream == null)
                    {
                        continue;
                    }

                    var fileName = document.FileName ?? string.Empty;

                    using var memoryStream = new MemoryStream();
                    await stream.CopyToAsync(memoryStream);
                    byte[] bytes = memoryStream.ToArray();
                    var entry = archive.CreateEntry(fileName, CompressionLevel.Fastest);
                    await using var entryStream = entry.Open();
                    await entryStream.WriteAsync(bytes);
                }
            }

            zipStream.Position = 0;

            return ServiceOperationResult.CreateWithSuccess(zipStream);
        }
    }
}
