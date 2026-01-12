using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models.Constants;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    [Authorize(Roles = $"{AppRoles.Admin}")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            return View();
        } 
        
        public async Task<IActionResult> Orders()
        {
            var orders = await _orderService.GetForListAsync();
            return View(orders);
        }
    }
}
