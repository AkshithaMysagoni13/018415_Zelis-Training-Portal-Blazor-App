using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TrainingPortalMvcApp.Models;

namespace TrainingPortalMvcApp.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                HttpClient authClient = new HttpClient();
                string userName = User.Identity.Name;
                string role = User.Claims.ToArray()[4].Value;
                string secretKey = "iam akshitha from zelis hyderabad galaxy building";
                string token = await authClient.GetStringAsync($"http://localhost:5179/api/Auth/{userName}/{role}/{secretKey}");
                HttpContext.Session.SetString("token", token);
            }
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
