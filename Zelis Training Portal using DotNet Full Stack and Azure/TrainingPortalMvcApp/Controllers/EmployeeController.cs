using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TrainingPortalMvcApp.Models;

namespace TrainingPortalMvcApp.Controllers
{

    [Authorize]
    public class EmployeeController : Controller
    {
        HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5023/api/employee/") };
        // GET: EmployeeController
        public async Task<ActionResult> Index()
        {
            string token = HttpContext.Session.GetString("token");
            if (string.IsNullOrEmpty(token))
            {
                HomeController homeController = new HomeController();
                homeController.Index();
                token = HttpContext.Session.GetString("token");
            }
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>($"");
            return View(employees);
        }

        // GET: EmployeeController/Details/5
        public async Task<ActionResult> Details(int empid)
        {
            Employee emp = await client.GetFromJsonAsync<Employee>($"{empid}");
            return View(emp);
        }

        // GET: EmployeeController/Create
        public async Task<ActionResult> Create()
        {
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Employee employee)
        {

            await client.PostAsJsonAsync<Employee>("", employee);
            return RedirectToAction(nameof(Index));

        }

        // GET: EmployeeController/Edit/5
        [Route("Employee/Edit/{empid}")]

        public async Task<ActionResult> Edit(int empid)
        {
            Employee emp = await client.GetFromJsonAsync<Employee>($"{empid}");
            return View(emp);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Employee/Edit/{empid}")]
        public async Task<ActionResult> Edit(int empid, Employee employee)
        {

            await client.PutAsJsonAsync<Employee>($"{empid}", employee);
            return RedirectToAction(nameof(Index));

        }

        // GET: EmployeeController/Delete/5
        [Route("Employee/Delete/{empid}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int empid)
        {
            Employee emp = await client.GetFromJsonAsync<Employee>($"{empid}");
            return View(emp);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]

        [Route("Employee/Delete/{empid}")]
        public async Task<ActionResult> Delete(int empid, IFormCollection collection)
        {

            await client.DeleteAsync($"{empid}");
            return RedirectToAction(nameof(Index));

        }
    }
}