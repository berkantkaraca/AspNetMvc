using Microsoft.AspNetCore.Identity;
using MVC_Identity.Models.Entities;
using MVC_Identity.Models.ViewModels;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Services.Concretes
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppUserRole> _roleManager;

        public AccountService(UserManager<AppUser> userManager, RoleManager<AppUserRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IdentityResult?> Register(RegisterVM registerVM)
        {
            AppUser user = new AppUser
            {
                Address = "kadıköy",
                UserName = registerVM.Username,
                Email = registerVM.Email,

            };

            var result = await _userManager.CreateAsync(user, registerVM.ConfirmPassword);
            return result;
        }
    }
}
