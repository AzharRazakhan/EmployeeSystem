using EmployeeSystem.Data;
using EmployeeSystem.Model;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSystem.Service
{
    public class EmployeeRepository : IEmployeeRepository   
    {
        public readonly AppDbContext _context;
        
            public EmployeeRepository (AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAll(string? search, int page, int pageSize)
        {
            var query = _context.Employees.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(e => e.Name.Contains(search) || e.Email.Contains(search));
            }
            return await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Employee> GetById(int id)
        {
            return await _context.Employees.FindAsync(id);
        }

        public async Task<Employee> Add(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();   // <=== REQUIRED
            return employee;
        }


        public async Task Update(Employee employee)
        {
            _context.Employees.Update(employee);
           await _context.SaveChangesAsync();
           
        }

        public async Task Delete(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();  // <== REQUIRED
            }
        }

        public async Task<bool> EmailExists(string email, int? ignoreId = null)
        {
            return await _context.Employees.AnyAsync(e => e.Email == email && e.Id == ignoreId);
        }
    }
}
