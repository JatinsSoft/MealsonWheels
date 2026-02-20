using WC.Data.Query.Entities;

namespace WC.Data.Query.IRepository
{
    public interface ISystemQueryRepository
    {
        Task<List<BusinessUnit>> GetBusinessUnitDropdownAsync();
        Task<List<DocumentSection>> GetSectionDropdownAsync();
        Task<List<string?>> GetSolutionDropdownAsync(CancellationToken ct);
    }
}
