using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using TrainingPortalMvcApp.Models;

namespace TrainingPortalMvcApp.Controllers
{
    [Authorize]
    
    public class TechnologyController : Controller
    {
        HttpClient client = new HttpClient { BaseAddress = new Uri("http://localhost:5275/api/technology/") };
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
            List<Technology> technologies = await client.GetFromJsonAsync<List<Technology>>($"");
            return View(technologies);
        }

        // GET: TechnologyController/Details/5
        public async Task<ActionResult> Details(int techid)
        {
            Technology technology = await client.GetFromJsonAsync<Technology>($"{techid}");
            return View(technology);
        }

        // GET: TechnologyController/Create
        public async Task<ActionResult> Create()
        {

            return View();
        }

        // POST: TechnologyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Technology technology)
        {

            await client.PostAsJsonAsync<Technology>("",technology);
            return RedirectToAction(nameof(Index));
        }

        // GET: TechnologyController/Edit/5
        [Route("Technology/Edit/{techid}")]
        public async Task<ActionResult> Edit(int techid)
        {
            Technology technology = await client.GetFromJsonAsync<Technology>($"{techid}");
            return View(technology);

        }

        // POST: TechnologyController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Technology/Edit/{techid}")]
        public async Task<ActionResult> Edit(int techid, Technology technology)
        {

            await client.PutAsJsonAsync<Technology>($"{techid}", technology);
            return RedirectToAction(nameof(Index));

        }


        [Authorize(Roles = "Admin")]
        // GET: TechnologyController/Delete/5
        [Route("Technology/Delete/{techid}")]
        public async Task<ActionResult> Delete(int techid)
        {
            return View();
        }

        // POST: TechnologyController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Technology/Delete/{techid}")]
        public async Task<ActionResult> Delete(int techid, IFormCollection collection)
        {

            await client.DeleteAsync($"{techid}");
            return RedirectToAction(nameof(Index));

        }

        [Route("Technology/GetTechnologiesByLevel/{level}")]
        public async Task<ActionResult> GetTechnologiesByLevel(string level)
        {
            List<Technology> technology = await client.GetFromJsonAsync<List<Technology>>($"ByLevel/{level}");
            return View(technology);
        }

    }

}
