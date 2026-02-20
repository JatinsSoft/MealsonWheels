using MediatR;
using Microsoft.Extensions.Logging;
using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.IRepository;
using WC.Data.Shared.Enums;
using WC.Integration.Query.Process;
using WC.Shared.CommonHelper;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class ChangeUserStatusHandler : IRequestHandler<ChangeUserStatusCommand, ServiceOperationResult<bool>>
    {
        private readonly IAdminCommandRepository _repository;
        private readonly IMediator _mediator;
        private readonly IAdminSharepointSync _adminSharepointSync;
        private readonly ILogger<ChangeUserStatusHandler> _logger;

        public ChangeUserStatusHandler(IAdminCommandRepository repository, IMediator mediator, IAdminSharepointSync adminSharepointSync, ILogger<ChangeUserStatusHandler> logger)
        {
            _repository = repository;
            _mediator = mediator;
            _adminSharepointSync = adminSharepointSync;
            _logger = logger;
        }

        public async Task<ServiceOperationResult<bool>> Handle(ChangeUserStatusCommand request, CancellationToken cancellationToken)
        {
            var validation = await _repository.ValidateChangeUserStatusAsync(
                            request.LoggedInUserId,
                            request.UserId,
                            request.UserRoleId,
                            request.IsActive,
                            cancellationToken);

            if (!validation.isValid)
                return ServiceOperationResult.CreateWithFailure<bool>(validation.errorMsg);

              var result = await _repository.ChangeUserStatusAsync(request.UserRoleId, request.IsActive, request.LoggedInUserId,request.UserId, cancellationToken);

            if (result.RowsAffected > 0)
            {
                var userStatus = request.IsActive ? "activated" : "deactivated";
                await _mediator.Send(new AdminAuditLogUsersCommand
                {
                    ActionTypeId = request.IsActive ? (int)AuditActionTypes.TeamAccessActionTypeEnum.ActivateMember : (int)AuditActionTypes.TeamAccessActionTypeEnum.DeactivateMember,
                    PerformedByUserId = request.LoggedInUserId,
                    MemberRoleId = result.UserRole.RoleId,
                    MemberUserId = result.UserRole.UserId,
                    BusinessUnitId = result.UserRole.BusinessUnitId,
                    Remarks = $"User {userStatus} on {DateTime.Now}",
                    CreatedAt = DateTime.Now,
                    CreatedBy = request.LoggedInUserId
                }, cancellationToken);


                /* Call Status Change in Sharepoint
                 */
                 if (result.UserRole.RoleId != (int)Roles.Administrator)
                 {
                    if (request.IsActive)
                    {
                        var isGranted = await _adminSharepointSync.GrantPermissionsAdmin(result.UserRole.RoleId, result.assigned.BusinessUnit, result.assigned.Email, cancellationToken);
                        if (isGranted)
                        {
                            return ServiceOperationResult.CreateWithSuccess(true, request.IsActive
                                ? AppConstants.Admin.UserActive
                                : AppConstants.Admin.UserInactive);
                        }
                        else
                        {
                            return ServiceOperationResult.CreateWithFailure<bool>("Failed to update permissions in SharePoint.");
                        }
                    }
                    else
                    {
                        bool isRevoked = false;
                        try
                        {
                            isRevoked = await _adminSharepointSync.RevokePermissionsAdmin(result.UserRole.RoleId, result.assigned.BusinessUnit, result.assigned.Email, cancellationToken);

                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error revoking SharePoint permissions for user {UserId}", request.UserId);

                        }

                        if (isRevoked)
                        {
                            return ServiceOperationResult.CreateWithSuccess(true, request.IsActive
                                ? AppConstants.Admin.UserActive
                                : AppConstants.Admin.UserInactive);
                        }
                        else
                        {
                            return ServiceOperationResult.CreateWithFailure<bool>("Failed to Revoke permissions in SharePoint.");
                        }
                    }
                }
                else
                {
                    return ServiceOperationResult.CreateWithSuccess(true, request.IsActive
                                ? AppConstants.Admin.UserActive
                                : AppConstants.Admin.UserInactive);
                }
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<bool>(AppConstants.Admin.UserRoleNotFound);
            }

        }

    }
}
