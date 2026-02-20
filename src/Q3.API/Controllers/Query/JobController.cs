using AutoMapper;
using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Controllers.Abstractions;
using WC.Business.Query.Queries;
using WC.Shared.Config;
using WC.Shared.DTO.Job;
using WC.Shared.Command.Extensions;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
    public class JobController : ApiBaseController<JobController>
    {
        protected ILogger<JobController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public JobController(ILogger<JobController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("jobcodedetails")]
        public async Task<IActionResult> GetJobCodeDetails([FromQuery] JobIdDto jobIdDtoRequest)
        {
            var result = await _mediator.Send(new JobDetailsQuery { JobId = jobIdDtoRequest.JobId });
            return Ok(result);
        }

        [HttpGet("comments")]
        public async Task<IActionResult> GetJobComments([FromQuery] int jobId, [FromQuery] int sectionId)
        {
            var result = await _mediator.Send( new JobCommentsQuery
                        {
                            JobId = jobId,
                            SectionId = sectionId
                        }.WithUserDetails(UserContext, RoleContext), HttpContext.RequestAborted);

            return Ok(result);
        }


        [HttpGet("documentdetails")]
        public async Task<IActionResult> ViewDocumentDetails([FromQuery] ViewDocumentDetailsRequestDto requestDto)
        {
            var query = _mapper.Map<ViewDocumentDetailsQuery>(requestDto);

            var result = await _mediator.Send(query, HttpContext.RequestAborted);
            return Ok(result);
        }

        
        [HttpPost("finaldeclarationstatuscheck")]
        public async Task<IActionResult> FinalDeclarationStatusCheck([FromBody] FinalDeclarationStatusCheckRequestDto requestDto)
        {
            var query = _mapper.Map<FinalDeclarationStatusCheckQuery>(requestDto).WithUserDetails(UserContext, RoleContext); 
            var result = await _mediator.Send(query, HttpContext.RequestAborted);
            return Ok(result);
        }

        // Supplement Section also handled here
        [HttpPost("getsignoffdetails")]
        public async Task<IActionResult> GetSignOffDetails([FromBody] GetSignOffDetailsRequestDto dto)
        {
            var query = _mapper.Map<GetSignOffDetailsQuery>(dto);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet("clients")]
        public async Task<IActionResult> GetClients()
        {
            var result = await _mediator.Send(new GetClientsQuery());
            return Ok(result);
        }
        [HttpGet("jobcodes")]
        public async Task<IActionResult> GetJobCodesByClient([FromQuery] string clientName)
        {
            var result = await _mediator.Send(new GetJobCodesByClientQuery { ClientName = clientName}.WithUserDetails(UserContext, RoleContext), HttpContext.RequestAborted);
            return Ok(result);
        }

    }
}
