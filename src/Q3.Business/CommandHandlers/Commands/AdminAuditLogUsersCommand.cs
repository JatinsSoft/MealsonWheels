using MediatR;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class AdminAuditLogUsersCommand : IRequest<ServiceOperationResult<bool>>
    {
        public int? BusinessUnitId { get; set; }
        public int MemberUserId { get; set; }
        public int ActionTypeId { get; set; }
        public int PerformedByUserId { get; set; }
        public int MemberRoleId { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public int? ModifiedBy { get; set; }

    }
}
