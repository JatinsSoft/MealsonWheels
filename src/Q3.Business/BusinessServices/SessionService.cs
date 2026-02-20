using AutoMapper;

using System.IdentityModel.Tokens.Jwt;

using WC.Business.IBusinessServices;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;
using WC.Shared.CommonHelper;
using WC.Shared.DTO;
using WC.Shared.Enums;
using WC.Shared.OperationResult;

using static WC.Shared.Enums.Enum;

namespace WC.Business.BusinessServices
{
    public class SessionService : ISessionService
    {
        private readonly IUserQueryRepository _userQueryRepository;
        private readonly IJobQueryRepository _jobQueryRepository;
        private IMapper _mapper;

        public SessionService(IUserQueryRepository userQueryRepository, IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _userQueryRepository = userQueryRepository;
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<UserInformation>> FetchUserDetailsFromIdpTokenAndSetSession(JwtSecurityToken jwtSecurityToken, string jwtToken, CancellationToken ct)
        {
            string userEmail = MethodHelper.GetClaimValue(jwtSecurityToken.Claims, JwtClaims.Upn.GetDescription()) ?? string.Empty;
            if(string.IsNullOrEmpty(userEmail))
                userEmail = MethodHelper.GetClaimValue(jwtSecurityToken.Claims, JwtClaims.UniqueName.GetDescription()) ?? string.Empty;

            var userDetails = await _userQueryRepository.GetUserByEmailAsync(userEmail, ct);
            if (userDetails == null)
            {
                return ServiceOperationResult.CreateWithFailure<UserInformation>(string.Empty);
            }

            var userInformation = new UserInformation();

            if (jwtSecurityToken != null && jwtSecurityToken.Claims != null && jwtSecurityToken.Claims.Any())
            {
                userInformation = new UserInformation()
                {
                    Name = MethodHelper.GetClaimValue(jwtSecurityToken.Claims, JwtClaims.Name.GetDescription()) ?? string.Empty,
                    Email = MethodHelper.Zip(userEmail),
                    UserContext = MethodHelper.Zip(MethodHelper.FromObjectToJsonString(new UserContext()
                    {
                        UserId = userDetails.UserId,
                        Email = userEmail,
                        Bearer = jwtToken
                    })),
                    Roles = await GetRolesInformationForUser(userDetails, ct)
                };
            }

            return ServiceOperationResult.CreateWithSuccess(userInformation);
        }

        public async Task<(bool success, DateTime expiryTime)> RemoveIdpTokenAndSession(UserContext userContext)
        {
            return (true, DateTime.Now);
        }

        private async Task<List<RoleInformation>> GetRolesInformationForUser(User user, CancellationToken ct)
        {
            var rolesForUser = user.UserRoleUsers.Where(x => x.IsActive).Select(x => new RoleInformation
            {
                BusinessUnitId = x.BusinessUnitId,
                RoleId = x.RoleId,
                RoleMoniker = x.Role.RoleMoniker,
                RoleName = x.Role.RoleName,
                ZippedRoleContext = MethodHelper.Zip(MethodHelper.FromObjectToJsonString(new RoleContext()
                {
                    RoleId = x.RoleId,
                    RoleMoniker = x.Role.RoleMoniker
                })),
            }).ToList().Union(user.JobMembers.Where(x => x.IsActive).Select(x => new RoleInformation
                        {
                            BusinessUnitId = x.BusinessUnitId,
                            RoleId = x.RoleId,
                            RoleMoniker = x.Role.RoleMoniker,
                            RoleName = x.Role.RoleName,
                            ZippedRoleContext = MethodHelper.Zip(MethodHelper.FromObjectToJsonString(new RoleContext()
                            {
                                RoleId = x.RoleId,
                                RoleMoniker = x.Role.RoleMoniker
                            })),
                        })).DistinctBy(x => x.RoleId).OrderBy(x => x.RoleId).ToList();

            //if no roles for EP or EL in active DMS jobs, then we check historical jobs
            if(!string.IsNullOrWhiteSpace(user.EmployeeId))
            {
                var rolesFromHistoricalJobs = _mapper.Map<List<RoleInformation>>(await _jobQueryRepository.GetHistoricalRoles(user.EmployeeId.ToLower(), ct));
                rolesFromHistoricalJobs.ForEach(x => {
                    x.ZippedRoleContext = MethodHelper.Zip(MethodHelper.FromObjectToJsonString(new RoleContext()
                    {
                        RoleId = x.RoleId,
                        RoleMoniker = x.RoleMoniker
                    }));
                });

                rolesForUser.AddRange(rolesFromHistoricalJobs);
            }

            return rolesForUser.DistinctBy(x => x.RoleId).OrderBy(x => x.RoleId).ToList();
        }
    }
}
