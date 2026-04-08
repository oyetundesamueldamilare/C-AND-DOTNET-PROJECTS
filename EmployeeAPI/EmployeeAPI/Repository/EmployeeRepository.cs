using EmployeeAPI.Data;
using EmployeeAPI.DTO;
using EmployeeAPI.Models;
using EmployeeAPI.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;


namespace EmployeeAPI.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddEmployeeAsync(EmployeeDTO employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee), "No Employee");

            var newEmployee = new Employee
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber,
                //Department = employee.Department,
                EmployeeRole = employee.EmployeeRole
            };

            await _context.Employees.AddAsync(newEmployee);
            await _context.SaveChangesAsync();
            return newEmployee.Id;

        }
        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;
            return new EmployeeDTO
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber,
                //Department = employee.Department,
                EmployeeRole = employee.EmployeeRole
            };
        }
        public async Task DeleteEmployeeByIdAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                Console.WriteLine($"Employee with ID {employee} does not exists!");
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            Console.WriteLine($"Employee with ID {employee} has been deleted!");
        }

        public async Task<EmployeeDTO?> PutEmployeeAsync(int id, EmployeeDTO putDto)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return null;


            employee.FirstName = putDto.FirstName;
            employee.LastName = putDto.LastName;
            employee.Address = putDto.Address;
            employee.PhoneNumber = putDto.PhoneNumber;
            //employee.Department = putDto.Department;
            employee.EmployeeRole = putDto.EmployeeRole;

            await _context.SaveChangesAsync();

            return new EmployeeDTO
            {
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber,
                //Department = employee.Department,
                EmployeeRole = employee.EmployeeRole
            };

        }
        public async Task<bool> UpdateEmployeeDepartmentAsync(int id, int departmentId)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            employee.DepartmentId = departmentId;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

