using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_Identity.Models.Entities;
using MVC_Identity.Models.ViewModels;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;


        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            if (ModelState.IsValid)
            {

                var result = await _accountService.Register(registerVM);
                //minimum 8 karakter
                //en az bir büyük harf
                //en az bir küçük harf
                //öel karakter
                if (result.Succeeded)
                {
                    TempData["Success"] = "Kullanıcı oluşturuldu!";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["Error"] = "Hata meydana geldi!";
                    return View(registerVM);
                }

            }
            else
            {
                return View(registerVM);
            }

        }

    }
}
