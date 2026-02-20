using MediatR;
using WC.Shared.Command.Abstractions;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Commands
{

    public class ChangeTeamMemberStatusCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobMemberId { get; set; }
        public bool IsActive { get; set; }

    }

    public class AddTeamMemberCommand : BaseCommand, IRequest<ServiceOperationResult<int>>
    {
        public int JobId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int BusinessUnitId { get; set; }
        public string? Remark { get; set; }
        public int CreatedBy { get; set; }
    }

    public class EditTeamMemberCommand : BaseCommand, IRequest<ServiceOperationResult<bool>>
    {
        public int JobMemberId { get; set; }
        public int? NewRoleId { get; set; }
        public string? Remark { get; set; }

    }
}


