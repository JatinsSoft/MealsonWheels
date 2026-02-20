using AutoMapper;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Controllers.Abstractions;
using WC.Business.CommandHandlers.Commands;
using WC.Shared.Command.Extensions;
using WC.Shared.Config;
using WC.Shared.DTO.Team;

namespace WC.API.Controllers.Command
{
    [Route("api/command/[controller]")]

    public class TeamController : ApiBaseController<TeamController>
    {

        protected ILogger<TeamController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;


        public TeamController(ILogger<TeamController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }



        [HttpPut("status")]
        public async Task<IActionResult> ChangeTeamMemberStatus([FromBody] ChangeTeamMemberStatusRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(_mapper.Map<ChangeTeamMemberStatusCommand>(dto).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }


        [HttpPost("member")]
        public async Task<IActionResult> AddTeamMember([FromBody] AddTeamMemberRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<AddTeamMemberCommand>(dto).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }


        [HttpPut("edit")]
        public async Task<IActionResult> EditTeamMember([FromBody] EditTeamMemberRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<EditTeamMemberCommand>(dto).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }
    }
}

