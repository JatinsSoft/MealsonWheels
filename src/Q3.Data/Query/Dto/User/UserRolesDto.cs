namespace WC.Data.Query.Dto.User
{
    public record UserRolesDto(int RoleId, string RoleName, List<UserPermissionDto> UserPermissions);
}
