using EmployeeAPI.Data;
using EmployeeAPI.DTO;
using EmployeeAPI.Repository.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;


namespace EmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // GET api/employees/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDTO>> GetEmployee(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        // POST api/employees
        [HttpPost]
        public async Task<ActionResult> AddEmployee([FromBody] EmployeeDTO employeeDto)
        {
            if (employeeDto == null) return BadRequest();

            var newId = await _employeeRepository.AddEmployeeAsync(employeeDto);
            return CreatedAtAction(nameof(GetEmployee), new { id = newId }, newId);
        }

        // DELETE api/employees/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var existing = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (existing == null) return NotFound();

            await _employeeRepository.DeleteEmployeeByIdAsync(id);
            return NoContent(); // 204
        }

        // PUT api/employees/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<EmployeeDTO>> PutEmployee(int id, [FromBody] EmployeeDTO putDto)
        {
            if (putDto == null) return BadRequest();

            var updated = await _employeeRepository.PutEmployeeAsync(id, putDto);
            if (updated == null) return NotFound();

            return Ok(updated);

        }
        [HttpPatch("{id}/department")]
        public async Task<ActionResult> AssignDepartment(int id, [FromBody] int departmentId)
        {
            var success = await _employeeRepository.UpdateEmployeeDepartmentAsync(id, departmentId);
            if (!success)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return NoContent();
        }
    }
}






//        private readonly AppDbContext _dbcontext;
//        private readonly IEmployeeRepository _employeeRepository;

//        public EmployeeController(AppDbContext dbcontext, IEmployeeRepository employeerepository)
//        {
//            _dbcontext = dbcontext;
//            _employeeRepository = employeerepository;
//        }

//        // POST: api/Employee
//        [HttpPost]
//        public async Task<ActionResult<EmployeeDTO>> CreateEmployee([FromBody] EmployeeDTO employeeRequest)
//        {
//            if (employeeRequest == null)
//            {
//                return BadRequest("Employee data is required");
//            }

//            var newEmployeeId = await _employeeRepository.AddEmployeeAsync(employeeRequest);

//            var createdEmployee = await _employeeRepository.GetEmployeeByIdAsync(newEmployeeId);
//            if (createdEmployee == null)
//            {
//                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating employee");
//            }

//            return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmployee.Id }, createdEmployee);
//        }

//        // GET: api/Employee/{id}
//        [HttpGet("{id}")]
//        public async Task<ActionResult<EmployeeDTO>> GetEmployeeById(int id)
//        {
//            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
//            if (employee == null)
//            {
//                return NotFound($"Employee with ID {id} not found.");
//            }
//            return Ok(employee);
//        }
//    }
//}