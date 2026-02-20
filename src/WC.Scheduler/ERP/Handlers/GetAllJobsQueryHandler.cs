
using MediatR;

using Microsoft.Extensions.Logging;
using WC.Data.Query.Entities;
using WC.Data.Query.IRepository;

namespace WC.Scheduler.ERP.Handlers
{
    public class GetAllJobsQueryHandler : IRequestHandler<GetAllJobsQuery, List<Job>>
    {
        private readonly ILogger<GetAllJobsQueryHandler> _logger;
        private readonly IJobQueryRepository _jobQueryRepository;
        public GetAllJobsQueryHandler(ILogger<GetAllJobsQueryHandler> logger, IJobQueryRepository jobQueryRepository)
        {
            _logger = logger;
            _jobQueryRepository = jobQueryRepository;
        }
        public async Task<List<Job>> Handle(GetAllJobsQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Handling GetAllJobsQuery...");
            List<Job> queryResult = new List<Job>();
            try
            {
                queryResult = await _jobQueryRepository.GetAllJobs(cancellationToken);
            }
            catch (Exception aex)
            {
                _logger.LogError(aex,"Error occurred while fetching all jobs from the repository.");
            }

            if (queryResult == null)
            {
                _logger.LogWarning("No jobs found in the repository.");
                return new List<Job>();
            }

            _logger.LogInformation("Succdessfully Executed GetAllJobsQuery");
            return queryResult;
        }
    }
}
