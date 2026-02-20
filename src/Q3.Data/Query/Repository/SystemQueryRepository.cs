using Microsoft.EntityFrameworkCore;

using WC.Data.Query.EFContext;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;

namespace WC.Data.Query.Repository
{
    public class SystemQueryRepository : ISystemQueryRepository
    {
        private readonly WcEdmsQueriesContext _context;

        public SystemQueryRepository(WcEdmsQueriesContext context)
        {
            _context = context;
        }
        #region Get Business Unit Dropdown
        public async Task<List<BusinessUnit>> GetBusinessUnitDropdownAsync()
        {
            return await _context.BusinessUnits
                .Select(x => new BusinessUnit
                {
                    BusinessUnitId = x.BusinessUnitId,
                    Name = x.Name
                })
                .ToListAsync();
        }
        #endregion
        #region Get Section Dropdown
        public async Task<List<DocumentSection>> GetSectionDropdownAsync()
        {
            return await _context.DocumentSections
                .Select(x => new DocumentSection
                {
                    SectionId = x.SectionId,
                    SectionName = x.SectionName
                })
                .ToListAsync();
        }


        public async Task<List<string?>> GetSolutionDropdownAsync(CancellationToken ct)
        {
            var solutions =  await _context.Jobs
                .Select(x => x.Solution)
                .Distinct()
                .ToListAsync(ct);

            return solutions.Where(x => !string.IsNullOrEmpty(x)).ToList();
        }
        #endregion
    }
}
