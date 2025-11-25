using Dapper;
using TestDapper.Context;
using TestDapper.Interfaces;
using TestDapper.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TestDapper.Repository
{
    public class EmployeeSalaryRepository : IEmployeeSalaryRepository
    {
        private readonly DapperContext _context;

        public EmployeeSalaryRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeSalary>> GetAllSalaries()
        {
            var query = "SELECT * FROM EmployeeSalaries";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<EmployeeSalary>(query);
            }
        }

        public async Task<EmployeeSalary> GetSalaryById(int salaryId)
        {
            var query = "SELECT * FROM EmployeeSalaries WHERE SalaryID = @SalaryID";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<EmployeeSalary>(query, new { SalaryID = salaryId });
            }
        }

        public async Task<IEnumerable<EmployeeSalary>> GetSalariesByEmployeeId(int employeeId)
        {
            var query = "SELECT * FROM EmployeeSalaries WHERE EmployeeID = @EmployeeID";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<EmployeeSalary>(query, new { EmployeeID = employeeId });
            }
        }

        public async Task<int> AddSalary(EmployeeSalary salary)
        {
            var query = @"INSERT INTO EmployeeSalaries (EmployeeID, Salary, EffectiveDate)
                          VALUES (@EmployeeID, @Salary, @EffectiveDate)";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, salary);
            }
        }

        public async Task<int> UpdateSalary(EmployeeSalary salary)
        {
            var query = @"UPDATE EmployeeSalaries
                          SET EmployeeID=@EmployeeID,
                              Salary=@Salary,
                              EffectiveDate=@EffectiveDate
                          WHERE SalaryID=@SalaryID";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, salary);
            }
        }

        public async Task<int> DeleteSalary(int salaryId)
        {
            var query = "DELETE FROM EmployeeSalaries WHERE SalaryID=@SalaryID";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { SalaryID = salaryId });
            }
        }
    }
}
