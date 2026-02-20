using AutoMapper;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Controllers.Abstractions;
using WC.Business.CommandHandlers.Commands;
using WC.Business.Query.Queries;
using WC.Shared.Config;
using WC.Shared.DTO.Files;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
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

        [HttpGet("download")]
        public async Task<IActionResult> DownloadFile([FromQuery] DownloadFileRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<DownloadFileQuery>(dto));
            return Ok(result);
        }

        [HttpGet("downloadall")]
        public async Task<IActionResult> DownloadAllFiles([FromQuery] DownloadAllFilesRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<DownloadAllFilesQuery>(dto));

            if (result.Success && result.Payload != null)
            {
                return File(result.Payload.ToArray(), "application/zip", $"files.zip");
            }
            return BadRequest();
        }
    }
}
