using WC.Data.Query.Entities;

namespace WC.Data.Query.IRepository
{
    public interface IUserQueryRepository
    {
        Task<User?> GetUserByEmailAsync(string userEmail, CancellationToken ct);
    }
}
