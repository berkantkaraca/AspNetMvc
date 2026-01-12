using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models;
using MVC_Identity.Models.CartModel;
using MVC_Identity.Services.Abstracts;
using MVC_Identity.SessionHelpers;

namespace MVC_Identity.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;

        public HomeController(ILogger<HomeController> logger, IProductService productService)
        {
            _logger = logger;
           _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }
       
        public async Task<IActionResult> AddToCart(int id)
        {
            //Ürün arama iþlemi
            var product=await _productService.GetByIdAsync(id);

            //O ürünü sepete ekleme iþlemi
            Cart cartSession; //Ram'de tutuluyor.

            if (SessionHelper.GetProductFromJson<Cart>(HttpContext.Session, "sepet") == null)
                cartSession = new Cart();
            else
                cartSession = SessionHelper.GetProductFromJson<Cart>(HttpContext.Session, "sepet");

            //CartItem sýnýfýndan bir instance alýnacak.
            CartItem cartItem = new CartItem
            {
                Id = product.Id,
                ProductName = product.Name,
                Price = product.Price,
            };

            cartSession.AddItem(cartItem);//Ram'de tutuluyor.

            SessionHelper.SetJsonProduct(HttpContext.Session, "sepet", cartSession);
            TempData["Success"] = $"{product.Name} sepete eklendi";

            return RedirectToAction("Index");
        }

        public IActionResult MyCart()
        {
            if(SessionHelper.GetProductFromJson<Cart>(HttpContext.Session, "sepet") == null)
            {
                TempData["Error"] = "Sepetenizde herhangi bir ürün bulunmuyor.";
                return RedirectToAction("Index");
            }
            else
            {
                var sepet = SessionHelper.GetProductFromJson<Cart>(HttpContext.Session, "sepet");
                return View(sepet);
            }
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
