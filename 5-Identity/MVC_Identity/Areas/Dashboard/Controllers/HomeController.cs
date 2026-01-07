using Microsoft.AspNetCore.Mvc;

namespace MVC_Identity.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    public class HomeController : Controller
    {

        //Yönetime ait bütün işlemler bu area içerisinde gerçekleştirilecek.
        public IActionResult Index()
        {
            return View();
        }
    }
}
