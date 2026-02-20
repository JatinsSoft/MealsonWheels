using MediatR;

using WC.Shared.Command.Abstractions;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class ChangeUserStatusCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int UserId { get; set; }
        public int UserRoleId { get; set; }
        public bool IsActive { get; set; }
    }
}
