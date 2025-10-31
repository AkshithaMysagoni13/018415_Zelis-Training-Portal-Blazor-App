using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmployeeLibrary.Models;
using EmployeeLibrary.Repos;

namespace EmployeeWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        IEmployeeRepository employeeRepo;
        public EmployeeController(IEmployeeRepository repository)
        {
            employeeRepo = repository;
        }
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            List<Employee> employees = await employeeRepo.GetAllEmployeesAsync();
            return Ok(employees);
        }
        [HttpGet("{empid}")]
        public async Task<ActionResult> Get(int empid)
        {
            try
            {
                Employee employee = await employeeRepo.GetEmployeeAsync(empid);
                return Ok(employee);
            }
            catch (EmployeeException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult> Post(Employee employee)
        {
            try
            {
                await employeeRepo.NewEmployeeAsync(employee);
                HttpClient client = new HttpClient()
                {
                    BaseAddress = new Uri("http://localhost:5192/api/trainee/")
                };

                client.PostAsJsonAsync("Employee", new { employee.EmpId });
                return Created($"api/employee/{employee.EmpId}", employee);
            }
            catch (EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{empid}")]
        public async Task<ActionResult> Put(int empid, Employee employee)
        {
            try
            {
                await employeeRepo.UpdateEmployeeAsync(empid, employee);
                return Ok(employee);
            }
            catch (EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("{empid}")]
        public async Task<ActionResult> Delete(int empid)
        {
            try
            {
                await employeeRepo.DeleteEmployeeAsync(empid);
                return Ok();
            }
            catch (EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
