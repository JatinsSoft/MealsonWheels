using MediatR;

using WC.Shared.Command.Abstractions;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{
    public class SaveUserWithRoleCommand : BaseCommand, IRequest<ServiceOperationResult<string>>
    {
        public int UserId { get; set; }
        public int? UserRoleId { get; set; }
        public int RoleId { get; set; }
        public int? BusinessUnitId { get; set; }
    }
}