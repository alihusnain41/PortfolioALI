using Dapper;
using TestDapper.Context;
using TestDapper.Interfaces;
using TestDapper.Models;

namespace TestDapper.Repository
{
   
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DapperContext _context;

        public EmployeeRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            var query = "SELECT * FROM Employees";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryAsync<Employee>(query);
            }
        }

        public async Task<Employee> GetEmployeeById(int id)
        {
            var query = "SELECT * FROM Employees WHERE EmployeeID = @Id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id });
            }
        }

        public async Task<int> AddEmployee(Employee employee)
        {
            var query = @"INSERT INTO Employees (EmployeeName, Email, Age, Department, Status)
                      VALUES (@EmployeeName, @Email, @Age, @Department, @Status)";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, employee);
            }
        }

        public async Task<int> UpdateEmployee(Employee employee)
        {
            var query = @"UPDATE Employees
                      SET EmployeeName=@EmployeeName,
                          Email=@Email,
                          Age=@Age,
                          Department=@Department,
                          Status=@Status
                      WHERE EmployeeID=@EmployeeID";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, employee);
            }
        }

        public async Task<int> DeleteEmployee(int id)
        {
            var query = "DELETE FROM Employees WHERE EmployeeID=@Id";

            using (var connection = _context.CreateConnection())
            {
                return await connection.ExecuteAsync(query, new { Id = id });
            }
        }
    }

}
