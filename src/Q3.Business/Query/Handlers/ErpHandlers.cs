using MediatR;

using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Data.Shared.Enums;
using WC.Shared.DTO.Erp;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Handlers
{
    public class ClosedJobsQueryHandlers : IRequestHandler<JobStatusQuery, ServiceOperationResult<JobStatusResponseDto>>
    {
        private readonly IErpQueryRepository _erpQueryRepository;

        public ClosedJobsQueryHandlers(IErpQueryRepository erpQueryRepository)
        { 
            _erpQueryRepository = erpQueryRepository;   
        }

        public async Task<ServiceOperationResult<JobStatusResponseDto>> Handle(JobStatusQuery query, CancellationToken ct)
        { 
            var job = await _erpQueryRepository.GetJobStatus(query.JobId, ct);
            if (job == null)
            {
                return ServiceOperationResult.CreateWithSuccess(new JobStatusResponseDto { IsJobFound = false });
            }
            else
            {
                var jobStatus = job.Status switch
                {
                    (int)JobStatusEnums.Open => JobStatusEnums.Open.ToString(),
                    (int)JobStatusEnums.Close => JobStatusEnums.Close.ToString(),
                    _ => JobStatusEnums.Archive.ToString()
                };
                return ServiceOperationResult.CreateWithSuccess(new JobStatusResponseDto { IsJobFound = true, JobStatus = jobStatus });
            }

        }
    }
}
