using WC.Shared.Command.Abstractions;
using WC.Shared.DTO;

namespace WC.Shared.Command.Extensions
{
    public static class BaseCommandExtensions
    {
        public static BaseCommand WithUserDetails(this BaseCommand command, UserContext userContext, RoleContext roleContext)
        { 
            command.LoggedInUserId = userContext.UserId;
            command.LoggedInUserEmail = userContext.Email;
            command.CurrentUserRoleMoniker = roleContext.RoleMoniker;
            command.CurrentUserRoleId = roleContext.RoleId;

            return command;
        }
    }
}
