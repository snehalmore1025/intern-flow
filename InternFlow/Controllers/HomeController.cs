
using Microsoft.AspNetCore.Mvc;
using InternFlow.Models;

namespace InternFlow.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new InternTaskViewModel());
        }

        [HttpPost]
        public IActionResult Index(InternTaskViewModel model)
        {
            switch (model.TaskType)
            {
                case "Development":
                    model.TaskResult = new DevelopmentTask(
                        model.InternName,
                        model.TaskId,
                        model.Title,
                        model.Description,
                        model.SpecificDetail
                    );
                    break;

                case "Research":
                    model.TaskResult = new ResearchTask(
                        model.InternName,
                        model.TaskId,
                        model.Title,
                        model.Description,
                        model.SpecificDetail
                    );
                    break;

                case "Documentation":
                    model.TaskResult = new DocumentationTask(
                        model.InternName,
                        model.TaskId,
                        model.Title,
                        model.Description,
                        model.SpecificDetail
                    );
                    break;
            }

            return View(model);
        }
    }
}
