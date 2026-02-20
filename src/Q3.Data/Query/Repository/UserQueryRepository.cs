using Microsoft.EntityFrameworkCore;

using WC.Data.Query.EFContext;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;

namespace WC.Data.Query.Repository
{
    public class UserQueryRepository : IUserQueryRepository
    {
        private readonly WcEdmsQueriesContext _wcEdmsContext;

        public UserQueryRepository(WcEdmsQueriesContext dbContext) => _wcEdmsContext = dbContext;

        public async Task<User?> GetUserByEmailAsync(string userEmail, CancellationToken ct)
        {
            return await _wcEdmsContext.Users
                .Include(x => x.UserRoleUsers.Where(x => x.IsActive))
                .ThenInclude(x => x.Role)
                .Include(x => x.JobMembers.Where(x => x.IsActive))
                .ThenInclude(x => x.Role)
                .FirstOrDefaultAsync(x => x.Email == userEmail);
        }
    }
}
