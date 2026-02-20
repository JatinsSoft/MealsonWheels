namespace WC.Shared.DTO.User
{
    public record UserRolesDto(int RoleId, string RoleName, List<UserPermissionDto> UserPermissions);
}
