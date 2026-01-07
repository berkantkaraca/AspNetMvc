using Microsoft.AspNetCore.Mvc;

namespace MVC_DataTransfer.Controllers
{
    public class HomeController : Controller
    {
        //ViewData
        /*
          ViewData, controller'dan View'a yalnızca HTTP request süresi boyunca geçerli olan key-value mantığında çalışan veri taşıma yapısıdır. ViewData aynı zamanda dynamic bir tiptir. İçerisinde verileri object olarak saklarlar.

         */

        //ViewBag
        /*
         ViewBag, ViewData ile aynı mekanizmaya sahiptir. Sadece okunabilirliği artırmak amaçlı hayatımıza girmiştir.
         
         */

        //TempData
        /*
         TempData, bir http request den sonraki request'e (sayfa yönlendirmesi) veri taşımak için kullanılır. 
         
         */

        public IActionResult Index()
        {
            ViewData["title"] = "Ana Sayfa";
            ViewBag.Message = "bu mesaj viewbag içerisinde tutuluyor";
            TempData["SuccessMessage"] = "İşlem başarılı";

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
