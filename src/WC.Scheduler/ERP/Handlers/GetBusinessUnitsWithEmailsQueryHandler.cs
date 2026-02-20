using MediatR;
using WC.Data.Command.IRepository.ERP;
using WC.Scheduler.Orchestrator;

namespace WC.Scheduler.ERP.Handlers
{
    public class GetBusinessUnitsWithEmailsQueryHandler
    : IRequestHandler<GetBusinessUnitsWithEmails, bool>
    {
        private readonly IJobSyncRepository _jobSyncRepository;
        private readonly SharePointJobService _sharePointJobService;

        public GetBusinessUnitsWithEmailsQueryHandler(IJobSyncRepository jobSyncRepository, SharePointJobService sharePointJobService)
        {
            _jobSyncRepository = jobSyncRepository;
            _sharePointJobService = sharePointJobService;
        }

        public async Task<bool> Handle(GetBusinessUnitsWithEmails request, CancellationToken cancellationToken)
        {
            var result = await _jobSyncRepository.GetBusinessUnitsAsync(cancellationToken);
            await _sharePointJobService.EnsureBusinessUnitMapping(result);
            return true;
        }
    }
}
