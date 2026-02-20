using MediatR;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class AdminAuditLogGuidanceContentCommand : IRequest<ServiceOperationResult<bool>>
    {
        public int BusinessUnitId { get; set; }
        public int? SectionId { get; set; }
        public string OldDescription { get; set; }
        public string NewDescription { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
