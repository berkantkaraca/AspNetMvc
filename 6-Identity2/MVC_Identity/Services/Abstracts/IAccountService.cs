using Microsoft.AspNetCore.Identity;
using MVC_Identity.Models.ViewModels;

namespace MVC_Identity.Services.Abstracts
{
    public interface IAccountService
    {
        public Task<IdentityResult?> RegisterAsync(RegisterVM registerVM);
        public Task<SignInResult> LoginAsync(LoginVM loginVM);
        public Task LogoutAsync();
    }
}
