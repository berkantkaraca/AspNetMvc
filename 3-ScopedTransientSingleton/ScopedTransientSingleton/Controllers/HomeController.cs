using Microsoft.AspNetCore.Mvc;
using ScopedTransientSingleton.Models;
using ScopedTransientSingleton.Services;
using System.Diagnostics;

namespace ScopedTransientSingleton.Controllers
{
    public class HomeController : Controller
    {
        private ISingletonService _singletonService1;
        private ISingletonService _singletonService2;
        private readonly ITransientService _transientService1;
        private readonly ITransientService _transientService2;
        private readonly IScopedService _scopedService1;
        private readonly IScopedService _scopedService2;

        public HomeController(
            ISingletonService singletonService1, 
            ISingletonService singletonService2,
            ITransientService transientService1,
            ITransientService transientService2,
            IScopedService scopedService1,
            IScopedService scopedService2
            )
        {
            _singletonService1 = singletonService1;
            _singletonService2 = singletonService2;
           _transientService1 = transientService1;
           _transientService2 = transientService2;
            _scopedService1 = scopedService1;
            _scopedService2 = scopedService2;
        }


        public IActionResult Index()
        {

            //Singleton 
            var singletonInstance1 = _singletonService1.GetGuid();//ayný guid (proje boyunca)
            var singletonInstance2= _singletonService2.GetGuid();//ayný guid (proje boyunca)

            //Transient
            var transientInstance1=_transientService1.GetGuid(); //benzersiz guid
            var transientInstance2 = _transientService2.GetGuid();//benzersiz guid

            //Scoped
            var scopedInstance1 = _scopedService1.GetGuid();//ayný guid (istek boyunca)
            var scopedInstance2 = _scopedService2.GetGuid();//ayný guid (istek boyunca)

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
