using EmployeeAPI.DTO;

namespace EmployeeAPI.Repository.IRepository
{
    public interface IDepartmentRepository
    {
        Task<int> AddDepartmentAsync(DepartmentDTO department);
        Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync();
        Task<DepartmentDTO> GetDepartmentByIdAsync(int id);
        Task<bool> UpdateDepartmentAsync(int id, DepartmentDTO department);
        Task<bool> DeleteDepartmentAsync(int id);
    }
}
