
using InternFlow.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace InternFlow.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Create an object of Intern class
            Intern intern1 = new Intern(
                "Priya Sharma",
                "priya@gmail.com",
                21,
                "ASP.NET Core"
            );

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
