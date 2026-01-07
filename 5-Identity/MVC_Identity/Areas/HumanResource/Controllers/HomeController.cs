using Microsoft.AspNetCore.Mvc;

namespace MVC_Identity.Areas.HumanResource.Controllers
{
    [Area("HumanResource")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult HireAdverts()
        {
            return View();
        }

        public IActionResult MonthlyReport()
        {
            return View();
        }

        public IActionResult PersonData()
        {
            return View();
        }
    }
}
