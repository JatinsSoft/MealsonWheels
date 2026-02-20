using MediatR;

using Microsoft.AspNetCore.Http;

using WC.Shared.Command.Abstractions;
using WC.Shared.DTO.Files;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class UploadFilesCommand : BaseCommand, IRequest<ServiceOperationResult<UploadFilesResultDto>>
    {
        public int JobId { get; set; }
        public int SectionId { get; set; }
        public int? SubsectionId { get; set; }
        public IEnumerable<IFormFile> Files { get; set; } = [];
        public string? Remark { get; set; }
    }

    public class DeleteFilesCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int DocumentId { get; set; }
    }
}
