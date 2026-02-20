using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WC.API.Controllers.Abstractions;
using WC.Business.Query.Queries;
using WC.Shared.Config;
using WC.Shared.DTO.Admin;
using WC.Shared.OperationResult;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
    [ApiController]
    public class SystemController : ApiBaseController<SystemController>
    {
        protected ILogger<SystemController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public SystemController(ILogger<SystemController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("businessunits")]
        [ProducesResponseType(typeof(ServiceOperationResult<List<BusinessUnitDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBusinessUnitDropdown()
        {
            var result = await _mediator.Send(new GetBusinessUnitDropdownQuery());
            return Ok(result);
        }

        [HttpGet]
        [Route("sections")]
        [ProducesResponseType(typeof(ServiceOperationResult<List<SectionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSectionDropdown()
        {
            var result = await _mediator.Send(new GetSectionUnitDropdownQuery());
            return Ok(result);
        }

        [HttpGet]
        [Route("solutions")]
        public async Task<IActionResult> GetSolutionsDropdown()
        {
            var result = await _mediator.Send(new GetSolutionUnitDropdownQuery());
            return Ok(result);
        }
    }
}
