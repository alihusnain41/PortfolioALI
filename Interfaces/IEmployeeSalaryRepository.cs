using TestDapper.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TestDapper.Interfaces
{
    public interface IEmployeeSalaryRepository
    {
        Task<IEnumerable<EmployeeSalary>> GetAllSalaries();
        Task<EmployeeSalary> GetSalaryById(int salaryId);
        Task<IEnumerable<EmployeeSalary>> GetSalariesByEmployeeId(int employeeId);
        Task<int> AddSalary(EmployeeSalary salary);
        Task<int> UpdateSalary(EmployeeSalary salary);
        Task<int> DeleteSalary(int salaryId);
    }
}
