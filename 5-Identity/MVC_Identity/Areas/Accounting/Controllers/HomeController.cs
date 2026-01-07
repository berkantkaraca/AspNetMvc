using Microsoft.AspNetCore.Mvc;

namespace MVC_Identity.Areas.Accounting.Controllers
{
    [Area("Accounting")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
