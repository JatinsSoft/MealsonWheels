using AutoMapper;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Attributes;
using WC.API.Controllers.Abstractions;
using WC.Business.Query.Queries;
using WC.Shared.Config;
using WC.Shared.DTO.Erp;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
    [ApiKeyAuth]
    public class ErpController : ApiBaseController<ErpController>
    {
        protected ILogger<ErpController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ErpController(ILogger<ErpController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet("job/status")]
        public async Task<IActionResult> UploadFile([FromQuery] JobStatusRequestDto dto)
        {
            var result = await _mediator.Send(_mapper.Map<JobStatusQuery>(dto));
            return Ok(result);
        }
    }
}
