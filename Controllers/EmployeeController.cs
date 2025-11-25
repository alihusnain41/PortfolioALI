using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestDapper.Interfaces;
using TestDapper.Models;

namespace TestDapper.Controllers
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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repo.GetAllEmployees());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _repo.GetEmployeeById(id);
            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Employee employee)
        {
            await _repo.AddEmployee(employee);
            return Ok("Employee Added Successfully");
        }

        [HttpPut]
        public async Task<IActionResult> Update(Employee employee)
        {
            await _repo.UpdateEmployee(employee);
            return Ok("Employee Updated Successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteEmployee(id);
            return Ok("Employee Deleted Successfully");
        }
    }

}
