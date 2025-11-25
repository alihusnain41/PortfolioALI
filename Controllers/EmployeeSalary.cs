using Microsoft.AspNetCore.Mvc;
using TestDapper.Interfaces;
using TestDapper.Models;
using System.Threading.Tasks;

namespace TestDapper.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeSalaryController : ControllerBase
    {
        private readonly IEmployeeSalaryRepository _employeeSalaryRepository;

        public EmployeeSalaryController(IEmployeeSalaryRepository employeeSalaryRepository)
        {
            _employeeSalaryRepository = employeeSalaryRepository;
        }

        // GET: api/EmployeeSalary
        [HttpGet]
        public async Task<IActionResult> GetAllSalaries()
        {
            var salaries = await _employeeSalaryRepository.GetAllSalaries();
            return Ok(salaries);
        }

        // GET: api/EmployeeSalary/5
        [HttpGet("{salaryId}")]
        public async Task<IActionResult> GetSalaryById(int salaryId)
        {
            var salary = await _employeeSalaryRepository.GetSalaryById(salaryId);
            if (salary == null)
                return NotFound();

            return Ok(salary);
        }

        // GET: api/EmployeeSalary/employee/1
        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetSalariesByEmployee(int employeeId)
        {
            var salaries = await _employeeSalaryRepository.GetSalariesByEmployeeId(employeeId);
            return Ok(salaries);
        }

        // POST: api/EmployeeSalary
        [HttpPost]
        public async Task<IActionResult> AddSalary([FromBody] EmployeeSalary salary)
        {
            await _employeeSalaryRepository.AddSalary(salary);
            return Ok(salary);
        }

        // PUT: api/EmployeeSalary/5
        [HttpPut("{salaryId}")]
        public async Task<IActionResult> UpdateSalary(int salaryId, [FromBody] EmployeeSalary salary)
        {
            salary.SalaryID = salaryId;
            await _employeeSalaryRepository.UpdateSalary(salary);
            return Ok(salary);
        }

        // DELETE: api/EmployeeSalary/5
        [HttpDelete("{salaryId}")]
        public async Task<IActionResult> DeleteSalary(int salaryId)
        {
            await _employeeSalaryRepository.DeleteSalary(salaryId);
            return NoContent();
        }
    }
}
