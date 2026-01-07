using Microsoft.AspNetCore.Mvc;
using MVC_Introduction.Data;
using MVC_Introduction.Models;

namespace MVC_Introduction.Controllers
{
    public class HomeController : Controller
    {
        //public string Index()
        //{
        //    return "Anasayfa";
        //}

        public IActionResult Index()
        {

            List<string> list = new List<string>
            {
                "Data 1","Data 2","Data 3"
            };

            //Model transfer


            //15 dk ara


            return View(list);
        }


        //Get
       public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactModel contactModel)
        {
            ContactData.contacts.Add(contactModel);
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
