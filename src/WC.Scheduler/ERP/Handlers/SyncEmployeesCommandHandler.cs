using AutoMapper;

using MediatR;

using Microsoft.Extensions.Logging;

using System.Runtime;

using WC.Data.Command.IRepository.ERP;
using WC.Integration.DTO;
using WC.Integration.ERP.Models.Response;
using WC.Integration.IServices;
using WC.Scheduler.ERP.IBusinessServices;
using WC.Shared.Config;

namespace WC.Scheduler.ERP.Handlers
{
    public partial class SyncEmployeesCommandHandler : IRequestHandler<SyncEmployeesCommand, bool>
    {
        private readonly IErpEmployeeService _ErpEmployeeService;
        private readonly IEmployeeSyncRepository _employeeSyncRepository;
        private readonly ILogger<SyncEmployeesCommandHandler> _logger;
        private readonly IEmailNotificationService _emailService;
        private readonly ConfigurationOptions _settings;

        public SyncEmployeesCommandHandler(
            IErpEmployeeService erpEmployeeService,
            IEmployeeSyncRepository employeeSyncRepository,
            IMapper mapper,
            ILogger<SyncEmployeesCommandHandler> logger,
            IEmailNotificationService emailService,
            ConfigurationOptions settings)
        {

            _ErpEmployeeService = erpEmployeeService;
            _logger = logger;
            _employeeSyncRepository = employeeSyncRepository;
            _emailService = emailService;
            _settings = settings;
        }

        public async Task<bool> Handle(SyncEmployeesCommand request, CancellationToken cancellationToken)
        {
            var employees = await _ErpEmployeeService.GetUsersAsync(cancellationToken);
            if (employees == null || !employees.Any())
            {
                _logger.LogWarning("No employee data found to sync.");
                return false;
            }

            _logger.LogInformation("Inserting or updating {Count} employees in DB...", employees.Count);

            /** LOGIC CALL TO INSERT OR UPDATE EMPLOYEES IN DB **/
            var employeeSyncResult = await _employeeSyncRepository.SynchronizeEmployeeAsync(employees, cancellationToken);
            if (!employeeSyncResult.IsResult)
            {
                _logger.LogError("Employee synchronization failed.");
                return false;
            }
            _logger.LogInformation("Employee sync complete.");
            return true;
        }
    }

}
