using AutoMapper;
using MediatR;
using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class AuditTeamCommandHandler : IRequestHandler<AuditTeamCommand, ServiceOperationResult<bool>>
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private IMapper _mapper;
        public AuditTeamCommandHandler(IAuditLogRepository auditLogRepository, IMapper mapper)
        {
            _auditLogRepository = auditLogRepository;
            _mapper = mapper;
        }
        public async Task<ServiceOperationResult<bool>> Handle(AuditTeamCommand request, CancellationToken cancellationToken)
        {
            var result = await _auditLogRepository.SaveAuditLogTeamAsync(_mapper.Map<TeamAccessAuditLog>(request), cancellationToken);
            if (result)
            {
                return ServiceOperationResult.CreateWithSuccess(true, "Audit log saved successfully.");
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<bool>("Failed to save audit log.");
            }

        }
    }
}
