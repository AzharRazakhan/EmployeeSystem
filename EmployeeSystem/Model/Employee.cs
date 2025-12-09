using System.ComponentModel.DataAnnotations;

namespace EmployeeSystem.Model
{
    public class Employee
    {
       public int Id { get; set; }
       public string Name { get; set; }

        public string Email { get; set; }

        public string Department {  get; set; }

        [Range(1,double.MaxValue,ErrorMessage = "Salary must be postive")]
        public decimal Salary {  get; set; }
    }
}
