namespace TestDapper.Models
{
    public class EmployeeSalary
    {
        public int SalaryID { get; set; }
        public int EmployeeID { get; set; }
        public decimal Salary { get; set; }
        public DateTime EffectiveDate { get; set; }
    }
}
