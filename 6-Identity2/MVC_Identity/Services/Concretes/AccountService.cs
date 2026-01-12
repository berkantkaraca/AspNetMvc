using Microsoft.AspNetCore.Identity;
using MVC_Identity.Models.Constants;
using MVC_Identity.Models.Entities;
using MVC_Identity.Models.ViewModels;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Services.Concretes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppUserRole> _roleManager;
        private readonly SignInManager<AppUser> _signinManager;

        public AccountService(
            UserManager<AppUser> userManager, 
            RoleManager<AppUserRole> roleManager,
            SignInManager<AppUser> signinManager
            )
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signinManager = signinManager;
        }

        public async Task<SignInResult> LoginAsync(LoginVM loginVM)
        {
            var user=await _userManager.FindByEmailAsync(loginVM.Email);
            if (user is null)
                return SignInResult.Failed;

            //bu noktada kullanıcı sisteme dahil edilir.
          return  await _signinManager.PasswordSignInAsync(user, loginVM.Password, loginVM.RememberMe,false);
        }

        public async Task LogoutAsync()
        {
            await _signinManager.SignOutAsync();
        }

        public async Task<IdentityResult?> RegisterAsync(RegisterVM registerVM)
        {
            AppUser user = new AppUser
            {
                Address = "kadıköy",
                UserName = registerVM.Username,
                Email = registerVM.Email,

            };

            

            var result = await _userManager.CreateAsync(user, registerVM.ConfirmPassword);
            await _userManager.AddToRoleAsync(user, AppRoles.User);
            return result;
        }
    }
}
