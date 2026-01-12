using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models.Constants;

namespace MVC_Identity.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    [Authorize(Roles =$"{AppRoles.Admin}")]
    public class HomeController : Controller
    {

        //Yönetime ait bütün işlemler bu area içerisinde gerçekleştirilecek.
        public IActionResult Index()
        {
            return View();
        }
    }
}
