using MediatR;
using WC.Shared.DTO.Admin;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class GetBusinessUnitDropdownQuery : IRequest<ServiceOperationResult<List<BusinessUnitDto>>>
    {
    }
    public class GetSectionUnitDropdownQuery : IRequest<ServiceOperationResult<List<SectionDto>>>
    {
    }

    public class GetSolutionUnitDropdownQuery : IRequest<ServiceOperationResult<List<string?>>>
    {
    }
}
