using EmployeeSystem.Model;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;
        public EmployeesController(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search, int page = 1, int pageSize = 10)
        {
            var result = await _repo.GetAll(search, page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var empolyee = await _repo.GetById(id);
            if (empolyee == null) return NotFound();
            return Ok(empolyee);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (await _repo.EmailExists(employee.Email))
                return BadRequest("Email already Exits");
            var newEmployee = await _repo.Add(employee);

            return Ok(newEmployee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee employee)
        {
            if (id != employee.Id) return BadRequest("Id Mismatch");
            if (await _repo.EmailExists(employee.Email))
                return BadRequest("Email is already Exits");

            await _repo.Update(employee);
            return Ok(employee);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.Delete(id);
            return Ok(new { message = "Deleted Successfully" });

        }



    }
}
