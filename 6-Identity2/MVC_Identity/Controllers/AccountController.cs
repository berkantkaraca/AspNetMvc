using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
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

                var result = await _accountService.RegisterAsync(registerVM);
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


        public IActionResult Login(string returnUrl = null)
        {
            var model = new LoginVM { ReturnUrl = returnUrl };
            return View(model);
        }
       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginVM, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReturnUrl"] = returnUrl;
                return View(loginVM);
            }

            var result = await _accountService.LoginAsync(loginVM);

            if (!loginVM.ReturnUrl.IsNullOrEmpty())
                return Redirect(loginVM.ReturnUrl);


            
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            

            return RedirectToAction("Index", "Home");
        }

        public async  Task<IActionResult> LogOut()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Denied()
        {
            return View();
        }

    }
}
