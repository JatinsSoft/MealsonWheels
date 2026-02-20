using AutoMapper;

using MediatR;

using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Job;
using WC.Shared.OperationResult;

namespace WC.Business.Query.Handlers
{

    public class JobDetailsHandler : IRequestHandler<JobDetailsQuery, ServiceOperationResult<JobCodeDetailsDto>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public JobDetailsHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<JobCodeDetailsDto>> Handle(JobDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = await _jobQueryRepository.GetJobCodeDetails(request.JobId, cancellationToken);
            if (result != null)
            {
                return ServiceOperationResult.CreateWithSuccess(_mapper.Map<JobCodeDetailsDto>(result));
            }
            return ServiceOperationResult.CreateWithFailure<JobCodeDetailsDto>("No JobCode Details Found");
        }


    }

    public class ViewDocumentDetailsQueryHandler : IRequestHandler<ViewDocumentDetailsQuery, ServiceOperationResult<ViewDocumentDetailsResponseDto>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public ViewDocumentDetailsQueryHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<ViewDocumentDetailsResponseDto>> Handle(ViewDocumentDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = await _jobQueryRepository.GetDocumentDetailsAsync(request.JobId,
                request.SectionId,
                request.SubsectionId,
                cancellationToken);

            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<ViewDocumentDetailsResponseDto>(result));
        }
    }


    public class FinalDeclarationStatusCheckHandler : IRequestHandler<FinalDeclarationStatusCheckQuery, ServiceOperationResult<FinalDeclarationStatusCheckResponseDto>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public FinalDeclarationStatusCheckHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<FinalDeclarationStatusCheckResponseDto>> Handle(FinalDeclarationStatusCheckQuery request, CancellationToken cancellationToken)
        {
            var repoResponse = await _jobQueryRepository.GetFinalDeclarationStatusAsync(request.JobId,request.LoggedInUserId,request.CurrentUserRoleId, cancellationToken);

            if (repoResponse == null || repoResponse.Sections == null || !repoResponse.Sections.Any())
                return ServiceOperationResult.CreateWithFailure<FinalDeclarationStatusCheckResponseDto>("");

            var response = _mapper.Map<FinalDeclarationStatusCheckResponseDto>(repoResponse);

            return ServiceOperationResult.CreateWithSuccess(response);
        }
    }


    public class GetSignOffDetailsHandler : IRequestHandler<GetSignOffDetailsQuery, ServiceOperationResult<GetSignOffDetailsResponseDto>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public GetSignOffDetailsHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<GetSignOffDetailsResponseDto>> Handle(GetSignOffDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = await _jobQueryRepository.GetSignOffDetailsAsync(request.JobId, request.SectionId, request.Type, cancellationToken);

            if (result == null)
                return ServiceOperationResult.CreateWithFailure<GetSignOffDetailsResponseDto>("No sign-off details found.");

            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<GetSignOffDetailsResponseDto>(result));
        }

    }
    public class GetClientsHandler : IRequestHandler<GetClientsQuery, ServiceOperationResult<List<GetClientResponseDto>>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public GetClientsHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<List<GetClientResponseDto>>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
        {
            var result = await _jobQueryRepository.GetAllClientsAsync(cancellationToken);

            if (result == null || !result.Any())
                return ServiceOperationResult.CreateWithFailure<List<GetClientResponseDto>>("No clients found.");

            var mapped = _mapper.Map<List<GetClientResponseDto>>(result);
            return ServiceOperationResult.CreateWithSuccess(mapped);
        }
    }


    public class GetJobCodesByClientHandler : IRequestHandler<GetJobCodesByClientQuery, ServiceOperationResult<List<GetJobCodeDto>>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public GetJobCodesByClientHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<List<GetJobCodeDto>>> Handle(GetJobCodesByClientQuery request, CancellationToken cancellationToken)
        {
            var clientName = request.ClientName?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(clientName))
                return ServiceOperationResult.CreateWithFailure<List<GetJobCodeDto>>("Client name is required.");

            var result = await _jobQueryRepository.GetJobCodesByClientAsync(clientName, request.LoggedInUserId,request.CurrentUserRoleId, cancellationToken);

            if (result == null || !result.Any())
                return ServiceOperationResult.CreateWithFailure<List<GetJobCodeDto>>("No job codes found for the given client.");

            var mapped = _mapper.Map<List<GetJobCodeDto>>(result);
            return ServiceOperationResult.CreateWithSuccess(mapped);
        }
    }
}
