using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models.Constants;
using MVC_Identity.Models.Context;
using MVC_Identity.Models.ViewModels;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Areas.Accounting.Controllers
{
    [Area("Accounting")]
    [Authorize(Roles =$"{AppRoles.Accounter}")]
    public class HomeController : Controller
    {
        private readonly ProjectContext _context;
        private readonly IAccountingService _service;

        public HomeController(ProjectContext context, IAccountingService service)
        {
            _context = context;
            _service = service;
        }

        public IActionResult Index()
        {
            AccountingVM accountingVM = _service.GetMonthlySales();

            return View(accountingVM);
        }
    }
}
