using MediatR;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class AuditTeamCommand  : Audit, IRequest<ServiceOperationResult<bool>>
    {
        public int MemberUserId { get; set; }
        public int JobMemberId { get; set; }
    }


}
