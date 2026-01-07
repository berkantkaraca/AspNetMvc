using Microsoft.AspNetCore.Mvc;
using ModelSending.Models.Entities;
using ModelSending.Models.PageVms;

namespace ModelSending.Controllers
{
    public class HomeController : Controller
    {
        //Veri transfleri
        //Model Sending yöntemiyle veri göndermek: Referans tipi gibi davranan referans tiplerinde tercih etmemiz gereken çok kolay ve cok kuvvetli bir yaklasımdır.

        //Data Transfer yontemiyle veri göndermek: Basit ve ilkel tip gibi davranan verilerde tercih edilmesi dogru olan bir yöntemdir. Bu yöntemle de her ne kadar potansiyel olarak buradaki yapılarınız destek verse de kompleks tiplerle calısmak asla tercih edilmez.


        public IActionResult Index()
        {

            //Eger bir View metodu bir string argüman ile cagrılıyorsa artık icinde cagrıldıgı Action isminde bir sayfa aramaz sizin ona verdiginiz string argüman isminde bir View sayfası arar. Ancak bilmelisiniz ki bir View'in bu sekilde kullanılması standart degildir. Cünkü biz View'ların Action isimleriyle denk düsmesini isteriz ki projemiz icerisinde barındırılan kodlar temiz bir şekilde gözüksün. 

            //View metodu, icerisine bir argüman verilmeden cagrıldıgı zaman Action icerisindeyse o Action ile aynı isimde View döndürme görevine sahiptir. Ancak bir View metoduna explicit sekilde string bir tipte argüman verilirse o zaman o isimde bir View'i döndürmeye calısır. 

            //Aynı zamanda bir View metodunun yaratılacak View sayfasına Model gönderme yöntemiyle bir veri gönderme kabiliyeti vardır. Eger View metodunuz baska overloadlarında acıkca belirtilmeyen tipte tek bir argüman alırsa otomatik olarak bu Model Sending yöntemiyle front end'e bir veri gönderecektir. Burada dikkat etmeniz gereken şey o tek argümanın tipinin baska overloadlarda acıkca belirtilmiş olmasıdır(Mesela tek string parametreli overloadi) Böyle bir durumda Model göndermiş olmazsınız View ismi vermiş olursunuz. Cünkü C# dili explicit tanımlamalara her zaman öncelik verir. Eger string bir argümanı model olarak göndermek isterseniz o zaman explicit olarak onun object oldugunu belirtmelisiniz. 

            return View("Deneme" as object); //Burada "Deneme" degerinde string tipte bir model göndermiş olduk. .

            //Bir Model gönderildigi zaman kesinlikle aynı tipte karsılanmak zorundadır. 
        }


        public IActionResult CategoryList()
        {
            //Bir sayfanın sadece bir Model'i olabilir
            List<Category> categories = new List<Category>
            {
                new Category() {Id = 1 ,CategoryName = "Tatlılar"},
                new Category() {Id = 2 ,CategoryName = "Tuzlular"},
                new Category() {Id = 3 ,CategoryName = "Icecekler"},
                new Category() {Id = 4 ,CategoryName = "Mezeler"},
            };

            List<Product> products = new()
            {
                new Product{Id = 1, ProductName = "Tadelle"},
                new Product{Id = 2, ProductName = "Biskrem"},
                new Product{Id = 3, ProductName = "Çizi"},
            };

            HomeIndexPageVm hiPVm = new()
            {
                Categories = categories,
                Products = products
            };

            return View(hiPVm);
        }
    }
}
