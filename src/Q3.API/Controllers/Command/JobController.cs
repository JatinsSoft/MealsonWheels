using AutoMapper;
using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Controllers.Abstractions;
using WC.Business.CommandHandlers.Commands;
using WC.Shared.Config;
using WC.Shared.Command.Extensions;
using WC.Shared.DTO.Job;
using WC.Shared.DTO;


namespace WC.API.Controllers.Command
{
    [Route("api/command/[controller]")]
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

        [HttpPost("description")]
        public async Task<IActionResult> SaveDescription([FromBody] SaveJobSectionDescriptionDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request payload.");

            var result = await _mediator.Send(_mapper.Map<SaveDescriptionCommand>(dto), HttpContext.RequestAborted);

            return Ok(result);
        }


        [HttpPost("comment")]
        public async Task<IActionResult> AddComment([FromBody]CommentDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<AddCommentCommand>(dto).WithUserDetails(UserContext, RoleContext), HttpContext.RequestAborted);

            return Ok(result);
        }


        [HttpPost("signoff")]
        public async Task<IActionResult> AddSignOff([FromBody] SignOffRequestDto dto)
        {
            var command = _mapper.Map<AddSignOffCommand>(dto).WithUserDetails(UserContext, RoleContext);
            var result = await _mediator.Send(command, HttpContext.RequestAborted);
            return Ok(result);
        }



        [HttpPost("finaldeclaration")]
        public async Task<IActionResult> AddFinalDeclaration([FromBody] FinalDeclarationRequestDto dto)
        {
            var command = _mapper.Map<FinalDeclarationCommand>(dto).WithUserDetails(UserContext, RoleContext);
            var result = await _mediator.Send(command, HttpContext.RequestAborted);

            return Ok(result);
        }


        [HttpPost("reopendecision")]
        public async Task<IActionResult> SaveReopenDecision([FromBody] ReopenRequestDecisionDto dto)
        {
            var command = _mapper.Map<ReopenRequestDecisionCommand>(dto).WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost("reopendecisionemail")]
        public async Task<IActionResult> SaveReopenDecisionEmail([FromBody] ReopenRequestDecisionEmailDto dto)
        {
            var command = _mapper.Map<ReopenRequestDecisionEmailCommand>(dto).WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, HttpContext.RequestAborted);
            return Ok(result);
        }

        [HttpPost("reopen")]
        public async Task<IActionResult> SaveReopenReason([FromBody] ReopenRequestCreateDto dto)
        {
            var command = _mapper.Map<CreateReopenRequestCommand>(dto)
                                 .WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, HttpContext.RequestAborted);
            return Ok(result);
        }



        [HttpPost("interimsectionsignoff")]
        public async Task<IActionResult> AddInterimSectionSignOff([FromBody] DeliverableInterimSectionSignOffRequestDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request payload.");

            var command = _mapper.Map<AddDeliverableInterimSectionSignOffCommand>(dto)
                                 .WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, HttpContext.RequestAborted);
            return Ok(result);
        }


        [HttpPost("dms")]
        public async Task<IActionResult> CreateDms([FromBody] CreateDmsRequestDto dto)
        {

            var command = _mapper.Map<CreateDmsCommand>(dto)
                                 .WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, HttpContext.RequestAborted);

            return Ok(result);
        }

        [HttpDelete("comment/delete")]
        public async Task<IActionResult> DeleteComment([FromBody] DeleteCommentRequestDto dto)
        {
            var command = _mapper.Map<DeleteCommentCommand>(dto).WithUserDetails(UserContext, RoleContext);

            var result = await _mediator.Send(command, HttpContext.RequestAborted);

            return Ok(result);
        }

        [HttpPut("comment")]
        public async Task<IActionResult> EditComment([FromBody] EditCommentsRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<EditCommentCommand>(dto).WithUserDetails(UserContext, RoleContext),HttpContext.RequestAborted);

            return Ok(result);
        }
    }
}

