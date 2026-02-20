using AutoMapper;

using MediatR;

using Microsoft.AspNetCore.Mvc;

using WC.API.Controllers.Abstractions;
using WC.Business.Query.Queries;
using WC.Shared.Command.Extensions;
using WC.Shared.Config;
using WC.Shared.DTO.Dashboard;

namespace WC.API.Controllers.Query
{
    [Route("api/query/[controller]")]
    public class DashboardController : ApiBaseController<DashboardController>
    {
        protected ILogger<DashboardController> _logger;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public DashboardController(ILogger<DashboardController> logger, IMediator mediator, IMapper mapper, ConfigurationOptions configurationOptions) : base(logger, configurationOptions)
        {
            _logger = logger;
            _mediator = mediator;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("getqrmg")]
        public async Task<IActionResult> GetQrmgDashboardResults([FromBody] QrmgDashboardRequestDto  qrmgDashboardRequest)
        {
            var result = await _mediator.Send(_mapper.Map<QrmgDashboardQuery>(qrmgDashboardRequest));
            return Ok(result);
        }

        [HttpPost]
        [Route("getengagement")]
        public async Task<IActionResult> GetEngagementDashboardResults([FromBody] EngagementDashboardRequestDto engagementDashboardRequest)
        {
            var result = await _mediator.Send(_mapper.Map<EngagementDashboardQuery>(engagementDashboardRequest).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }

        [HttpPost]
        [Route("getpillarleader")]
        public async Task<IActionResult> GetPillarLeaderDashboardResults([FromBody] PillarLeaderDashboardRequestDto pillarLeaderDashboardRequest)
        {
            var result = await _mediator.Send(_mapper.Map<PillarLeaderDashboardQuery>(pillarLeaderDashboardRequest).WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }

        [HttpPost]
        [Route("getarchivedashboard")]
        public async Task<IActionResult> GetArchiveDashboard([FromBody] ArchiveDashboardRequestDto archiveDashboardRequest)
        {
            var result = await _mediator.Send(_mapper.Map<ArchiveDashboardQuery>(archiveDashboardRequest)
                .WithUserDetails(UserContext, RoleContext));
            return Ok(result);
        }

    }
}
