using EmployeeLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLibrary.Repos
{
    public class EFEmployeeRepository : IEmployeeRepository
    {
        ZelisEmployeeDBContext ctx = new ZelisEmployeeDBContext();
        public async Task DeleteEmployeeAsync(int empid)
        {
            Employee employee2del = await GetEmployeeAsync(empid);
            try
            {
                ctx.Employees.Remove(employee2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await ctx.Employees.ToListAsync();
            return employees;
        }

        public async Task<Employee> GetEmployeeAsync(int empid)
        {
            try
            {
                Employee employee = await (from e in ctx.Employees where e.EmpId == empid select e).FirstAsync();
                return employee;
            }
            catch
            {
                throw new EmployeeException("no such employee found!");
            }
        }

        public async Task NewEmployeeAsync(Employee employee)
        {
            try
            {
                await ctx.Employees.AddAsync(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }

        public async Task UpdateEmployeeAsync(int empid, Employee employee)
        {
            Employee emp2edit = await GetEmployeeAsync(empid);
            emp2edit.EmpName = employee.EmpName;
            emp2edit.Email = employee.Email;
            emp2edit.Phone = employee.Phone;
            emp2edit.Designation = employee.Designation;

            try
            {
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }
    }
}
