using Microsoft.Extensions.Logging;
using System.Net.Mail;
using WC.Data.Command.Entities;
using WC.Integration.ERP.ERPInterfaces;
using WC.Scheduler.ERP.IBusinessServices;

namespace WC.Scheduler.ERP.BusinessServices
{
    public class ErpEmployeeService : IErpEmployeeService
    {
        private readonly IErpEmployeSyncApi _employeeApi;
        private readonly ILogger<ErpEmployeeService> _logger;
        public ErpEmployeeService(IErpEmployeSyncApi eRPEmployeeSync, ILogger<ErpEmployeeService> logger)
        {
            _employeeApi = eRPEmployeeSync;
            _logger = logger;

        }
        public async Task<List<User>> GetUsersAsync(CancellationToken cancellationToken)
        {
            try
            {
                var response = await _employeeApi.GetUsersAsync(cancellationToken);

                if (!response.Success || response.Data == null)
                {
                    _logger.LogWarning(
                        "Failed to fetch employees from ERP API. Success: {Success}, Data is null: {IsDataNull}",
                        response.Success,
                        response.Data == null);

                    return new List<User>();
                }

                return response.Data
                    .Where(x => IsValidEmail(x.Email))
                    .Select(x =>
                    {
                        var email = x.Email.Trim();

                        return new User
                        {
                            EmployeeId = x.EmployeeId,
                            FirstName = GetNamePart(x.EmployeeName, "first"),
                            LastName = GetNamePart(x.EmployeeName, "last"),
                            Name = x.EmployeeName,
                            Email = email,
                            Location = x.Location,
                            CreatedOn = DateTime.Now,
                            ModifiedOn = DateTime.Now,
                            IsActive = x.EmpStatus.Equals("active", StringComparison.OrdinalIgnoreCase)
                        };
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching users from ERP API");
                throw;
            }
        }


        public static string GetNamePart(string employeeName, string partToPick)
        {
            if (string.IsNullOrWhiteSpace(employeeName))
                return "";

            var parts = employeeName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string firstName;
            string lastName;

            if (parts.Length == 1)
            {
                firstName = parts[0];
                lastName = "";
            }
            else
            {
                lastName = parts[^1];               
                firstName = string.Join(" ", parts[..^1]);
            }

            partToPick = partToPick?.ToLower();

            return partToPick switch
            {
                "first" => firstName,
                "last" => lastName,
                _ => ""            
            };
        }

        private static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim(); 

            try
            {
                var addr = new MailAddress(email);
                return addr.Address.Equals(email, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }


    }
}
