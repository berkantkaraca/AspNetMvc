using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models.Constants;
using MVC_Identity.Services.Abstracts;
using System.Threading.Tasks;

namespace MVC_Identity.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    [Authorize(Roles = $"{AppRoles.Admin}")]
    public class ProductManagementController : Controller
    {
        private readonly ICategoryService _categoryService;

        public ProductManagementController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryService.GetForListAsync();
            return View(categories);
        }
    }
}
