using Day2_Collection_CRUD_Server.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day2_Collection_CRUD_Server.Models
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private IEmployeeRepository _repository;

        public EmployeeController(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = _repository.GetAllEmployees();
            return Ok(employees);
        }

        [HttpGet("id/{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _repository.GetEmployeeById(id);
            if (employee == null)
                return NotFound($"Employee with ID {id} not found");
            return Ok(employee);
        }

        [HttpGet("dept/{dept}")]
        public IActionResult GetEmployeesByDept(string dept)
        {
            var employees = _repository.GetEmployeesByDept(dept);
            if (!employees.Any())
                return NotFound($"No employees found in department: {dept}");
            return Ok(employees);
        }

        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _repository.AddEmployee(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            var existing = _repository.GetEmployeeById(id);
            if (existing == null)
                return NotFound($"Employee with ID {id} not found");

            _repository.UpdateEmployee(id, employee);
            return Ok(employee);
        }

        [HttpPatch("email/{id}")]
        public IActionResult UpdateEmployeeEmail(int id, [FromQuery] string newEmail)
        {
            var existing = _repository.GetEmployeeById(id);
            if (existing == null)
                return NotFound($"Employee with ID {id} not found");

            _repository.UpdateEmployeeEmail(id, newEmail);
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _repository.GetEmployeeById(id);
            if (employee == null)
                return NotFound($"Employee with ID {id} not found");

            _repository.DeleteEmployee(id);
            return NoContent();
        }
    }
}
