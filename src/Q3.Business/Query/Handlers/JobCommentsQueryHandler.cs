using AutoMapper;
using MediatR;
using WC.Business.Query.Queries;
using WC.Data.Query.IRepository;
using WC.Shared.DTO.Job;

using WC.Shared.OperationResult;


namespace WC.Business.Query.Handlers
{
    public class JobCommentsQueryHandler : IRequestHandler<JobCommentsQuery, ServiceOperationResult<List<GetCommentDto>>>
    {
        private readonly IJobQueryRepository _jobQueryRepository;
        private readonly IMapper _mapper;

        public JobCommentsQueryHandler(IJobQueryRepository jobQueryRepository, IMapper mapper)
        {
            _jobQueryRepository = jobQueryRepository;
            _mapper = mapper;
        }

        public async Task<ServiceOperationResult<List<GetCommentDto>>> Handle(JobCommentsQuery request, CancellationToken cancellationToken)
        {
            var comments = await _jobQueryRepository.GetJobComments(request.JobId, request.SectionId,request.LoggedInUserId, cancellationToken);

            if (comments == null || !comments.Any())
                return ServiceOperationResult.CreateWithFailure<List<GetCommentDto>>(string.Empty);

            return ServiceOperationResult.CreateWithSuccess(_mapper.Map<List<GetCommentDto>>(comments));
        }

    }
}
