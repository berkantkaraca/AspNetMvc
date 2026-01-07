using Microsoft.AspNetCore.Mvc;

namespace MVCIntro.Controllers
{
    //Her istek geldiğinde hc nesnesi oluşturulur ve view döndürülür. View döndürüldükten sonra hc nesnesi bellekten atılır.
    //HomeController hc = new HomeController();
    //hc.Index();
    public class HomeController : Controller
    {
        //MVC'de Controller içerisinde olan metotlara Action denir.

        //MVC'de Action'lar çok önemlidir. Çünkü BackEnd işlemlerinizi, HTTP'e göre görev yapmasını istediginiz tüm işlemlerinizi Controller'daki Action'lar yapar.
 
        //Eger MVC'de bir Action'a HTTP Request tipi vermezseniz, Action otomatik olarak HttpGet yönteminde çalışır.

        //MVC'de URL'e yazdıgınız controller yoksa veya controller varsa ama icerisindeki Action yoksa aynı hatayı alırsınız.

        //MVC'de projenizin sayfayı size getirebilmesi icin sadece Controller ve Action yetmez. Action'in döndürebilecegi bir View olması gerekir. Yani bir sayfa olması gerekir.

        //MVC metot güdümlüdür.
        public HomeController()
        {

        }
        
        public IActionResult Index()
        {
            //View metodu eger argümansız cagrılıyor ise hangi Action icerisinde ise o icinde bulundugu Action isminde bir View'i mimarinizin Views klasorunde, icinde bulundugu Controller ile aynı isimde bir klasorun icerisinde arayacaktır. Yani icinde bulundugu Action ile aynı isme sahip olan bir View'i döndürmeye calısacaktır.
            return View();
            //return View("Deneme");
        }

        public IActionResult Deneme()
        {
            return View();
        }
    }
}
