using AutoMapper;
using MediatR;
using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using WC.Integration.Query.Process;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class TeamCommandHandler : IRequestHandler<ChangeTeamMemberStatusCommand, ServiceOperationResult<bool>>
    {
        private readonly ITeamCommandRepository _repository;
        private readonly IMediator _mediator;
        private readonly IAdminSharepointSync _adminSharepointSync;

        public TeamCommandHandler(ITeamCommandRepository repository, IMediator mediator, IAdminSharepointSync adminSharepointSync)
        {
            _repository = repository;
            _mediator = mediator;
            _adminSharepointSync = adminSharepointSync;
        }

        public async Task<ServiceOperationResult<bool>> Handle(ChangeTeamMemberStatusCommand request, CancellationToken cancellationToken)
        {
            if (request.IsActive)
            {
                var validationResult = await _repository.ValidateChangeStatusAsync(request.JobMemberId, request.IsActive, request.LoggedInUserId, cancellationToken);
                if(!validationResult.isValid)
                    return ServiceOperationResult.CreateWithFailure<bool>(validationResult.errorMsg);
            }

            var status = await _repository.ChangeTeamMemberStatusAsync(request.JobMemberId, request.IsActive, request.LoggedInUserId, cancellationToken);

            if (status.result <=0)
                return ServiceOperationResult.CreateWithFailure<bool>("User not found or failed to update status.");
            if (status.result >= 0)
            {
                var userStatus = request.IsActive ? "Activated" : "Deactivated";
                var loggedInUserName = await _repository.GetUserNameByIdAsync(request.LoggedInUserId, cancellationToken);

                try
                {
                    var auditObj = new AuditTeamCommand
                    {
                        ActionTypeId = request.IsActive ? (int)AuditActionTypes.TeamAccessActionTypeEnum.ActivateMember : (int)AuditActionTypes.TeamAccessActionTypeEnum.DeactivateMember,
                        JobId = status.JobMember.JobId,
                        PerformedByUserId = request.LoggedInUserId,
                        ActionTimeStamp = DateTime.Now,
                        UserRoleId = status.JobMember.RoleId,
                        MemberUserId = status.JobMember.UserId,
                        Remarks = $"{userStatus} by {loggedInUserName}",
                        JobMemberId = request.JobMemberId
                    };
                    await _mediator.Send(auditObj, cancellationToken);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }

            if (request.IsActive)
            {
                await _adminSharepointSync.GrantPermissionsTeamAccess(status.mapping.JobId, status.mapping.BusinessUnitName, status.mapping.Email, cancellationToken);
            }
            else
            {
                await _adminSharepointSync.RevokePermissionsTeamAccess(status.mapping.JobId, status.mapping.BusinessUnitName, status.mapping.Email, cancellationToken);
            
            }

            return ServiceOperationResult.CreateWithSuccess(
                true,
                request.IsActive ? "User activated successfully." : "User deactivated successfully."
            );
        }
    }

    public class AddTeamMemberCommandHandler : IRequestHandler<AddTeamMemberCommand, ServiceOperationResult<int>>
    {
        private readonly ITeamCommandRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IAdminSharepointSync _adminSharepointSync;

        public AddTeamMemberCommandHandler(ITeamCommandRepository repository, IMapper mapper, IMediator mediator, IAdminSharepointSync adminSharepointSync)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
            _adminSharepointSync = adminSharepointSync;
        }

        public async Task<ServiceOperationResult<int>> Handle(AddTeamMemberCommand request, CancellationToken cancellationToken)
        {
            var (isValid, errorMsg) = await _repository.ValidateAddRoleAsync(request.JobId, request.RoleId, null, request.UserId, cancellationToken);

            if (!isValid)
                return ServiceOperationResult.CreateWithFailure<int>(errorMsg);

            var teamMemberEntity = _mapper.Map<JobMember>(request);
            teamMemberEntity.IsActive = true;
            teamMemberEntity.UserId = request.UserId;
            teamMemberEntity.CreatedBy = request.LoggedInUserId;
            teamMemberEntity.CreatedAt = DateTime.Now;
            teamMemberEntity.IsActive = true;

            var status = await _repository.AddTeamMemberAsync(teamMemberEntity, cancellationToken);
            var loggedInUserName = await _repository.GetUserNameByIdAsync(request.LoggedInUserId, cancellationToken);
            var  teamMemberName  = await _repository.GetUserNameByIdAsync(request.UserId, cancellationToken);
            if (status.result <= 0)
                return ServiceOperationResult.CreateWithFailure<int>("Failed to add team member.");
            if (status.result > 0)
            {
                await _mediator.Send(new AuditTeamCommand
                {
                    ActionTypeId = (int)AuditActionTypes.TeamAccessActionTypeEnum.AddMember,
                    JobId = request.JobId,
                    PerformedByUserId = request.LoggedInUserId,
                    ActionTimeStamp = DateTime.Now,
                    UserRoleId = request.RoleId,
                    MemberUserId = request.UserId,
                    Remarks = $"{teamMemberName} Added by {loggedInUserName} on {DateTime.Now}",
                    JobMemberId = status.JobMemberId
                }, cancellationToken);

                await _adminSharepointSync.GrantPermissionsTeamAccess(status.mapping.JobId, status.mapping.BusinessUnitName, status.mapping.Email, cancellationToken);
            }
            return ServiceOperationResult.CreateWithSuccess(status.JobMemberId, "Team member added successfully.");
        }
    }


    public class EditTeamMemberHandler : IRequestHandler<EditTeamMemberCommand, ServiceOperationResult<bool>>
    {
        private readonly ITeamCommandRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAdminSharepointSync _adminSharepointSync;
        private readonly IMediator _mediator;

        public EditTeamMemberHandler(ITeamCommandRepository teamRepository, IMapper mapper, IAdminSharepointSync adminSharepointSync, IMediator mediator)
        {
            _repository = teamRepository;
            _mapper = mapper;
            _adminSharepointSync = adminSharepointSync;
            _mediator = mediator;
        }

        public async Task<ServiceOperationResult<bool>> Handle(EditTeamMemberCommand request, CancellationToken cancellationToken)
        {
            
            var existingMember = await _repository.GetJobMemberByIdAsync(request.JobMemberId, cancellationToken);
            if (existingMember == null)
                return ServiceOperationResult.CreateWithFailure<bool>("Team member not found.");

            if (request.NewRoleId.HasValue)
            {
                var (isValid, errorMsg) = await _repository.ValidateEditTeamMemberAsync(
                    request.JobMemberId,
                    request.NewRoleId.Value,
                    existingMember.UserId,
                    existingMember.JobId,request.LoggedInUserId,
                    cancellationToken);

                if (!isValid)
                    return ServiceOperationResult.CreateWithFailure<bool>(errorMsg);
            }
            
            var status = await _repository.UpdateTeamMemberAsync(request.JobMemberId, request.NewRoleId,request.Remark,request.LoggedInUserId, cancellationToken);

            if (status.result <= 0)
                return ServiceOperationResult.CreateWithFailure<bool>("Failed to update team member.");

            await _mediator.Send(new AuditTeamCommand
            {
                ActionTypeId = (int)AuditActionTypes.TeamAccessActionTypeEnum.EditMember,
                JobId = status.JobMember.JobId,
                PerformedByUserId = request.LoggedInUserId,
                ActionTimeStamp = DateTime.Now,
                UserRoleId = request.NewRoleId.GetValueOrDefault(),
                MemberUserId = status.JobMember.UserId,
                Remarks = $"User updated on {DateTime.Now}",
                JobMemberId = request.JobMemberId,
            }, cancellationToken);

            await _adminSharepointSync.GrantPermissionsTeamAccess(status.mapping.JobId, status.mapping.BusinessUnitName, status.mapping.Email, cancellationToken);
            return ServiceOperationResult.CreateWithSuccess(true, "Team member updated successfully.");
        }
    }
}





