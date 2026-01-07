using Microsoft.AspNetCore.Identity;
using MVC_Identity.Models.ViewModels;

namespace MVC_Identity.Services.Abstracts
{
    public interface IAccountService
    {
        public Task<IdentityResult?> Register(RegisterVM registerVM);
    }
}
