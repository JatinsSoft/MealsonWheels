using System.IdentityModel.Tokens.Jwt;
using WC.Shared.DTO;
using WC.Shared.OperationResult;

namespace WC.Business.IBusinessServices
{
    public interface ISessionService
    {
        public Task<ServiceOperationResult<UserInformation>> FetchUserDetailsFromIdpTokenAndSetSession(JwtSecurityToken jwtSecurityToken, string jwtToken, CancellationToken ct);
        public Task<(bool success, DateTime expiryTime)> RemoveIdpTokenAndSession(UserContext userContext);
    }
}
