using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WC.API.Controllers.Abstractions;
using WC.Business.Query.Queries;
using WC.Data.Query.Dto.Admin;
using WC.Shared.CommonHelper;
using WC.Shared.Config;
using WC.Shared.DTO.Admin;
using WC.Shared.OperationResult;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
    [ApiController]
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

        [HttpPost]
        [Route("getguidancecontents")]
        [ProducesResponseType(typeof(ServiceOperationResult<List<GuidanceContentDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGuidanceContentGridList([FromBody] GuidanceContentGridListQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("guidancecontentbybusinessId")]
        public async Task<IActionResult> GetGuidanceContentById([FromQuery] int businessUnitId)
        {
            var result = await _mediator.Send(new GuidanceContentByIdQuery(businessUnitId));
            if (result == null)
                return NotFound(new { Message = $"{AppConstants.Admin.NoRecordFound} {businessUnitId}"});
            return Ok(result);
        }

        [HttpPost("searchusersbynameoremail")]
        public async Task<IActionResult> SearchUsers([FromBody] SearchUserRequestDto request, CancellationToken ct)
        {
            var query = new SearchUserQuery
            {
                RoleId = request.RoleId,
                Name = request.Name,
                Email = request.Email
            };
            var result = await _mediator.Send(query, ct);
            return Ok(result);
        }

        [HttpPost("userlist")]
        public async Task<IActionResult> GetUserRolesList([FromBody] WC.Shared.DTO.Admin.AdminUserListRequestDto request, CancellationToken ct)
        {
            var mappedQuery = _mapper.Map<GetUserRoleListQuery>(request);
            var result = await _mediator.Send(mappedQuery, ct);
            return Ok(result);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserById([FromQuery] int userRoleId, CancellationToken ct)
        {
            var query = new GetUserRoleByIdQuery { UserRoleId = userRoleId };
            var result = await _mediator.Send(query, ct);

            if (result == null)
                return NotFound(AppConstants.Admin.UserRoleNotFound);

            return Ok(result);
        }
    }
}
