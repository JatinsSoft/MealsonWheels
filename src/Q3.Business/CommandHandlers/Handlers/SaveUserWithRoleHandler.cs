using MediatR;
using System.Collections.Generic;

using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using WC.Integration.Query.Process;
using WC.Shared.CommonHelper;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class SaveUserWithRoleHandler : IRequestHandler<SaveUserWithRoleCommand, ServiceOperationResult<string>>
    {
        private readonly IAdminCommandRepository _repository;
        private readonly IMediator _mediator;
        private readonly IAdminSharepointSync _adminSharepointSync;

        public SaveUserWithRoleHandler(IAdminCommandRepository repository, IMediator mediator, IAdminSharepointSync adminSharepointSync)
        {
            _repository = repository;
            _mediator = mediator;
            _adminSharepointSync = adminSharepointSync;
        }

        public async Task<ServiceOperationResult<string>> Handle(SaveUserWithRoleCommand request, CancellationToken cancellationToken)
        {
            var result = new ServiceOperationResult<string>();

            var validationResult = await _repository.ValidateAddEditUserAsync(
                   loggedInUserId: request.LoggedInUserId,
                   targetUserId: request.UserId,
                   userRoleId: request.UserRoleId,
                   roleId: request.RoleId,
                   businessUnitId: request.BusinessUnitId,
                   cancellationToken: cancellationToken
               );

            if (!validationResult.isValid)
            {
                return ServiceOperationResult.CreateWithFailure<string>(validationResult.errorMsg);
            }
           
            var rows = await _repository.SaveOrUpdateUserWithRoleAsync(request.UserId, request.UserRoleId, request.RoleId, request.BusinessUnitId, request.LoggedInUserId, cancellationToken);
            var existingRole = rows.currentAccessLevel;
            if (rows.Item1 > 0)
            {
                result = new ServiceOperationResult<string>();
                result.Success = true;
                result.SuccessMessage = request.UserRoleId.GetValueOrDefault() > 0
                    ? AppConstants.Admin.UserUpdatedSuccessfully
                    : AppConstants.Admin.UserCreatedSuccessfully;
                await _mediator.Send(new AdminAuditLogUsersCommand
                {
                    ActionTypeId = request.UserRoleId.GetValueOrDefault() > 0 ? (int)AuditActionTypes.TeamAccessActionTypeEnum.EditMember :(int)AuditActionTypes.TeamAccessActionTypeEnum.AddMember,
                    BusinessUnitId = (request.BusinessUnitId == 0)? null: request.BusinessUnitId,
                    PerformedByUserId = request.LoggedInUserId,
                    MemberRoleId = request.RoleId,
                    MemberUserId = request.UserId,
                    CreatedAt =  DateTime.Now,
                    CreatedBy = request.LoggedInUserId
                }, cancellationToken);
                
                if (request.RoleId != (int)Roles.Administrator)
                {
                    if (request.RoleId == (int)Roles.RiskAndQualityPillarLeader)
                    {
                        string getBu = string.Empty;
                        var checkBu = PickBusinessUnit(rows.Bu);
                        if (!checkBu.ismatched)
                        {
                            await _adminSharepointSync.RevokePermissionsAdmin(existingRole, rows.assigned.BusinessUnit, rows.assigned.Email ?? string.Empty, cancellationToken);
                        }

                        if (checkBu.ismatched)
                        {
                            if (rows.assigned.BusinessUnit != "")
                            {
                                getBu = rows.assigned.BusinessUnit;
                            }
                            else
                            {
                                getBu = checkBu.DerivedBusinessUnit.BusinessUnitName;
                            }
                        }
                        else
                        {
                            getBu = checkBu.DerivedBusinessUnit.BusinessUnitName;
                        }

                        await _adminSharepointSync.GrantPermissionsAdmin(request.RoleId, getBu, rows.assigned.Email ?? string.Empty, cancellationToken);
                    }
                    else if(request.RoleId == (int)Roles.QualityRiskManagementGroupLeader)
                    {
                        if(rows.IsCreated)
                        {
                            await _adminSharepointSync.GrantPermissionsAdmin(request.RoleId, "", rows.assigned.Email ?? string.Empty, cancellationToken);
                        }
                    }
                }
                else
                {
                   
                    await _adminSharepointSync.RevokePermissionsAdmin(existingRole, rows.assigned.BusinessUnit, rows.assigned.Email ?? string.Empty, cancellationToken);
                }

                
            }
            else
            {
                result.Success = false;
                result.SuccessMessage = AppConstants.Admin.NotFound;
            }
            return result;
        }

        public (WC.Data.Command.Repository.BusinessUnits DerivedBusinessUnit, bool ismatched) PickBusinessUnit(List<WC.Data.Command.Repository.BusinessUnits> list)
        {
            if (list.Count == 1)
            {
                var first = list[0];
                return (first, true);
            }
            else if(list.Count >= 2)
            {
                var first = list[0];
                var second = list[1];

                if (first.BusinessUnitId == second.BusinessUnitId)
                {
                    return (first, true);
                }
                else
                {
                    return (second, false);
                }
            }
            else
            {
                return (new WC.Data.Command.Repository.BusinessUnits(), true);
            }
        }
    }
}
