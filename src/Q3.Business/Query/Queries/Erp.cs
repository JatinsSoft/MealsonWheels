using MediatR;

using WC.Shared.DTO.Erp;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Queries
{
    public class JobStatusQuery : IRequest<ServiceOperationResult<JobStatusResponseDto>>
    {
        public string JobId { get; set; } = string.Empty;
    }
}
