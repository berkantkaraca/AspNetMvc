using Microsoft.AspNetCore.Mvc;
using MVC_DataTransfer.Models.Entities;
using MVC_DataTransfer.Models.ViewModels;
using MVC_DataTransfer.Repositories.Abstracts;

namespace MVC_DataTransfer.Controllers
{
    public class ProductController : Controller
    {
        //Dependency Injection
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IActionResult> Index()
        {
            var products = await _productRepository.GetAll();
          var productVM= products.Select(x => new ProductViewModel
          {
              Name = x.Name,
              Price = x.Price,
          });
            return View(productVM);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            //create
            TempData["Success"] = "Ürün Oluşturuldu";
            TempData["Error"] = "Hata Meydana geldi";
            return RedirectToAction("Index");
        }
    }
}
