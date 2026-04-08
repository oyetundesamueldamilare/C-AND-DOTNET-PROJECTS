using EmployeeAPI.DTO;
using EmployeeAPI.Models;
using System.Threading.Tasks;

namespace EmployeeAPI.Repository.IRepository
{
    public interface IEmployeeRepository
    {
        Task<int> AddEmployeeAsync(EmployeeDTO employee);
        Task<EmployeeDTO> GetEmployeeByIdAsync(int id);

        Task DeleteEmployeeByIdAsync(int id);

        Task<EmployeeDTO?> PutEmployeeAsync(int id, EmployeeDTO putDto);

        Task<bool> UpdateEmployeeDepartmentAsync(int id, int departmentId);
    }
}
