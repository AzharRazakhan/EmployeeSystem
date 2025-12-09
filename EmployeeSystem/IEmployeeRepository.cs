using EmployeeSystem.Model;

namespace EmployeeSystem
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>>GetAll(string search,int page, int pageSize);
        Task<Employee> GetById(int id);

        Task<Employee> Add(Employee employee);
        Task Update(Employee employee);
        Task Delete(int id);
        Task<bool> EmailExists(string email, int? ignoreId = null);
    }
}
