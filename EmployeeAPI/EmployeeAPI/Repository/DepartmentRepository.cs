using EmployeeAPI.Data;
using EmployeeAPI.DTO;
using EmployeeAPI.Repository.IRepository;

namespace EmployeeAPI.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<int> AddDepartmentAsync(DepartmentDTO department)
        {
            if (department == null) throw new ArgumentNullException("no deaprtment provided");
            var newDepartment = new Models.Department
            {
                Name = department.Name,
                Location = department.Location
            };
            _context.Departments.Add(newDepartment);
            _context.SaveChanges();
            return Task.FromResult(newDepartment.Id);
        }
      public Task<IEnumerable<DepartmentDTO>> GetAllDepartmentsAsync()
        {
            var departments = _context.Departments.Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Location = d.Location
            }).ToList();
            return Task.FromResult(departments.AsEnumerable());
        }
        public Task<DepartmentDTO> GetDepartmentByIdAsync(int id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.Id == id);
            if (department == null) return Task.FromResult<DepartmentDTO>(null);
            var departmentDTO = new DepartmentDTO
            {
                Id = department.Id,
                Name = department.Name,
                Location = department.Location
            };
            return Task.FromResult(departmentDTO);
        }

        public Task<bool> UpdateDepartmentAsync(int id, DepartmentDTO department)
        {
            var existingDepartment = _context.Departments.FirstOrDefault(d => d.Id == id);
            if (existingDepartment == null) return Task.FromResult(false);
            existingDepartment.Name = department.Name;
            existingDepartment.Location = department.Location;
            _context.SaveChanges();
            return Task.FromResult(true);
        }
        public Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = _context.Departments.FirstOrDefault(d => d.Id == id);
            if (department == null) return Task.FromResult(false);
            _context.Departments.Remove(department);
            _context.SaveChanges();
            return Task.FromResult(true);
        }
    }
    }