using WC.Data.Command.Entities;
using WC.Data.Command.Repository;
using WC.Data.Query.DTO;


namespace WC.Data.Command.IRepository
{
    public interface IAdminCommandRepository
    {
        Task<(int RowsAffected, List<(int SectionId, string PreContent)> AuditList)> UpdateGuidanceContentByBusinessUnitAsync(int businessUnitId, string content, int userId);
        Task<(int, bool IsCreated, ChangeStatusInput assigned, int currentAccessLevel, List<BusinessUnits> Bu)> SaveOrUpdateUserWithRoleAsync(int userId, int? userRoleId, int? roleId, int? businessUnitId, int? loginUserId,CancellationToken cancellationToken);
        Task<(int RowsAffected, UserRole UserRole, ChangeStatusInput assigned)> ChangeUserStatusAsync(int userRoleId, bool isActive, int loginUserId, int userId, CancellationToken cancellationToken);

        Task<(bool isValid, string errorMsg)> ValidateAddEditUserAsync(int loggedInUserId, int targetUserId, int? userRoleId, int roleId, int? businessUnitId, CancellationToken cancellationToken);
        Task<(bool isValid, string errorMsg)> ValidateChangeUserStatusAsync(int loggedInUserId, int targetUserId, int userRoleId, bool isActive, CancellationToken cancellationToken);
        Task<bool> HasActiveRoleAsync(int userId, int roleId, int? userRoleId, CancellationToken cancellationToken);
        Task<UserRole?> GetActiveRNQByBusinessUnitAsync(int businessUnitId, CancellationToken cancellationToken);
        Task<UserRole?> GetActiveRNQForUserAsync(int userId, CancellationToken cancellationToken);
    }
}

