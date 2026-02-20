using AutoMapper;
using MediatR;
using WC.Data.Query.IRepository;
using WC.Shared.OperationResult;

namespace WC.Scheduler.ERP.Handlers
{
    public class GetSubSectionHandler : IRequestHandler<GetSubSectionsQuery, ServiceOperationResult<List<string>>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public GetSubSectionHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<List<string>>> Handle(GetSubSectionsQuery request, CancellationToken cancellationToken)
        {
            var result = await _jobQueryRepository.GetSubSectionNames(cancellationToken);

            if (result == null)
                return ServiceOperationResult.CreateWithFailure<List<string>>("No sign-off details found.");

            return ServiceOperationResult.CreateWithSuccess(result);
        }

    }

}

