namespace WC.Integration.ERP.Models.Response
{
    public class Employee
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Entity { get; set; }
        public string? Bu { get; set; } 
        public string? Designation { get; set; }
        public string? Location { get; set; }
        public string? EmpStatus { get; set; }
    }
}
