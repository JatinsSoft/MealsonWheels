using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WC.API.Controllers.Abstractions;
using WC.Business.CommandHandlers.Commands;
using WC.Shared.Command.Extensions;
using WC.Shared.Config;
using WC.Shared.DTO.Admin;

namespace WC.API.Controllers.Command
{
    [Route("api/command/[controller]")]
    public class AdminController : ApiBaseController<AdminController>
    {
        protected ILogger<AdminController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public AdminController(ILogger<AdminController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPut("guidancecontent")]
        public async Task<IActionResult> UpdateGuidanceContent([FromBody] UpdateGuidanceContentCommand command)
        {
            var result = await _mediator.Send((UpdateGuidanceContentCommand)command.WithUserDetails(UserContext, RoleContext));
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("user")]
        public async Task<IActionResult> SaveUserWithRole([FromBody] SaveUserWithRoleRequestDto dto, CancellationToken ct)
        {
            var command = _mapper.Map<SaveUserWithRoleCommand>(dto).WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }

        [HttpPut("status")]
        public async Task<IActionResult> ChangeUserStatus([FromBody] ChangeUserStatusRequestDto dto, CancellationToken ct)
        {
            var command = _mapper.Map<ChangeUserStatusCommand>(dto).WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, ct);
            return Ok(result);
        }
    }
}
