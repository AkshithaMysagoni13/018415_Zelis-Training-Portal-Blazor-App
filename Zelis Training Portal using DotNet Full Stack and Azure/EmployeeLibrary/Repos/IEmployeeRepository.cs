using EmployeeLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLibrary.Repos
{
    public interface IEmployeeRepository
    {
        Task NewEmployeeAsync(Employee employee);
        Task<Employee> GetEmployeeAsync(int empid);
        Task<List<Employee>> GetAllEmployeesAsync();
        Task UpdateEmployeeAsync(int empid, Employee employee);
        Task DeleteEmployeeAsync(int empid);
    }
}
