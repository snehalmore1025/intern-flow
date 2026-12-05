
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
                "Snehal More",
                "snehal@gmail.com",
                22,
                "ASP.NET Core"
            );
            intern1.InternId = 101;
            intern1.DurationInMonths = 6;
            intern1.CollegeName = "ABC College";

            // Invalid values
            intern1.Age = -5;
            intern1.DurationInMonths = 15;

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
