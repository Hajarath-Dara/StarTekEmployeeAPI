using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarTekEmployeeAPI.IRepository;
using StarTekEmployeeAPI.Models;
using StarTekEmployeeAPI.Repository;

namespace StarTekEmployeeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeController(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("GetDepartments")]
        public async Task<IActionResult> GetDepartments()
        {
            var data = await _repo.GetDepartmentsAsync();
            return Ok(data);
        }
        [HttpGet("GetCountry")]
        public async Task<IActionResult> GetCountriesAsync()
        {
            var data = await _repo.GetCountriesAsync();
            return Ok(data);
        }

        [HttpGet("states/{countryId}")]
        public async Task<IActionResult> GetStates(int countryId)
        {
            var data = await _repo.GetStatesByCountryAsync(countryId);
            return Ok(data);
        }
        [HttpGet("cities/{stateId}")]
        public async Task<IActionResult> GetCities(int stateId)
        {
            var data = await _repo.GetCitiesByStateAsync(stateId);
            return Ok(data);
        }

        [HttpGet("GetEmployeeDetails")]
        public async Task<IActionResult> Get()
        {
            var employees = await _repo.GetAllAsync();
            return Ok(employees);
        }

        //[HttpPost("CreateEmployee")]
        //public async Task<IActionResult> Post([FromBody] Employee employee)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var newId = await _repo.CreateAsync(employee);
        //    employee.EmployeeID = newId;

        //    return CreatedAtAction(nameof(Get), new { id = newId }, employee);
        //}

        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = await _repo.CreateAsync(employee);
            employee.EmployeeID = newId;
            return CreatedAtAction(nameof(Create), new { id = newId }, employee);
        }


        [HttpPut("Update/{employeeId}")]
        public async Task<IActionResult> Put(int employeeId, [FromBody] Employee employee)
        {
            if (employeeId != employee.EmployeeID)
                return BadRequest("Employee ID mismatch");

            await _repo.UpdateAsync(employee);
            return NoContent();
        }

        [HttpDelete("Delete/{employeeId}")]
        public async Task<IActionResult> Delete(int employeeId)
        {
            await _repo.DeleteAsync(employeeId);
            return NoContent();
        }

        [HttpGet("GetEmployeeByID/{EmployeeId}")]
        public async Task<IActionResult> GetEmployeeById(int EmployeeId)
        {
            //var employee = await _repo.GetEmployeeById(id);
            var employee = await _repo.GetByIdAsync(EmployeeId);

            if (employee == null)
                return NotFound(new { message = "Employee ID is not found" });

            return Ok(employee);
        }

        // ✅ GET: api/employee
        [HttpGet("EmployeeList")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _repo.GetAllEmpListAsync();

            if (employees == null || !employees.Any())
                return NotFound(new { message = "No employees found" });

             return Ok(employees);
        }
    }
}
