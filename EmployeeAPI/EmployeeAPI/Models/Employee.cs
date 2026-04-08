namespace EmployeeAPI.Models
{
    public class Employee
    {   public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        //public string Department { get; set; } = string.Empty;
        public string? EmployeeRole { get; set; } = string.Empty;
        // Foreign key (nullable - employee may not be assigned to a department yet)
        public int? DepartmentId { get; set; }

        // Navigation property
        public Department? Department { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

    }
}
