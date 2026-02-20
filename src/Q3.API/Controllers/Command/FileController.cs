using AutoMapper;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Controllers.Abstractions;
using WC.Business.CommandHandlers.Commands;
using WC.Shared.Command.Extensions;
using WC.Shared.Config;
using WC.Shared.DTO.Files;

namespace WC.API.Controllers.Command
{
    [Route("api/command/[controller]")]
    public class FileController : ApiBaseController<FileController>
    {
        protected ILogger<FileController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public FileController(ILogger<FileController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] UploadFilesRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<UploadFilesCommand>(dto).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteFile([FromQuery] DeleteFilesRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<DeleteFilesCommand>(dto).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }
    }
}
