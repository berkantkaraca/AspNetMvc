using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models.Constants;

namespace MVC_Identity.Areas.HumanResource.Controllers
{
    [Area("HumanResource")]
    [Authorize(Roles = $"{AppRoles.Hr}")]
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
