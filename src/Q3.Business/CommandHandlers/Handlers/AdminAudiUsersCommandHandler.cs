using AutoMapper;
using MediatR;
using WC.Business.CommandHandlers.Commands;
using WC.Data.Command.Entities;
using WC.Data.Command.IRepository;
using WC.Shared.OperationResult;

namespace WC.Business.CommandHandlers.Handlers
{
    public class AdminAudiUsersCommandHandler : IRequestHandler<AdminAuditLogUsersCommand, ServiceOperationResult<bool>>
    {
        private readonly IAuditLogRepository _auditLogRepository;
        private IMapper _mapper;
        public AdminAudiUsersCommandHandler(IAuditLogRepository auditLogRepository, IMapper mapper)
        {
            _auditLogRepository = auditLogRepository;
            _mapper = mapper;
        }
        public async Task<ServiceOperationResult<bool>> Handle(AdminAuditLogUsersCommand request, CancellationToken cancellationToken)
        {
            var result = await _auditLogRepository.SaveAdminAuditLogUsersAsync(_mapper.Map<AdminAuditLogUser>(request), cancellationToken);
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
