using MediatR;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class AuditDocumentCommand : Audit, IRequest<ServiceOperationResult<bool>>
    {
        public int? SectionId { get; set; }
        public int? DocumentId { get; set; }
    }
}
