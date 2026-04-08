using EmployeeAPI.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
         [HttpPost]
         public async Task<ActionResult> AddDepartment([FromBody] DTO.DepartmentDTO departmentDto)
         {
             if (departmentDto == null) return BadRequest();
             var newId = await _departmentRepository.AddDepartmentAsync(departmentDto);
             return CreatedAtAction(nameof(AddDepartment), new { id = newId }, newId);
         }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DTO.DepartmentDTO>>> GetAllDepartments()
        {
            var departments = await _departmentRepository.GetAllDepartmentsAsync();
            return Ok(departments);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<DTO.DepartmentDTO>> GetDepartmentById(int id)
        {
            var department = await _departmentRepository.GetDepartmentByIdAsync(id);
            if (department == null) return NotFound();
            return Ok(department);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateDepartment(int id, [FromBody] DTO.DepartmentDTO departmentDto)
        {
            if (departmentDto == null) return BadRequest();
            var result = await _departmentRepository.UpdateDepartmentAsync(id, departmentDto);
            if (!result) return NotFound();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteDepartment(int id)
        {
            var result = await _departmentRepository.DeleteDepartmentAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }

}
