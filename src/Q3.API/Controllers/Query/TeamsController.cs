using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WC.API.Controllers.Abstractions;
using WC.Business.Query.Queries;
using WC.Shared.Config;
using WC.Shared.DTO.Job;
using WC.Shared.DTO.Team;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
    public class TeamsController : ApiBaseController<TeamsController>
    {

        protected ILogger<TeamsController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public TeamsController(ILogger<TeamsController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }
        [HttpPost("getmembers")]
        public async Task<IActionResult> GetJobMembers([FromBody] JobRequestTeams requestDto)
        {
            var query = _mapper.Map<GetJobMembersQuery>(requestDto);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("getactionhistorybyjobid")]
        public async Task<IActionResult> GetActionHistoryByJobId([FromBody] GetJobMembersRequestDto requestDto)
        {
            var query = _mapper.Map<GetActionHistoryQuery>(requestDto);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("getjobMember")]
        public async Task<IActionResult> GetJobMemberDetails([FromBody] GetJobMemberDetailsRequestDto dto, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetJobMemberDetailsQuery { JobMemberId = dto.JobMemberId }, ct);
            return Ok(result);
        }
    }
}
