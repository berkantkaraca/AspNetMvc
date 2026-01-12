using System.ComponentModel.DataAnnotations;

namespace MVC_Identity.Models.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Email boş olamaz!")]
        [EmailAddress(ErrorMessage = "email formatında giriş yapın")]
        [Display(Name = "Eposta")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Şifre boş olamaz!")]
        [Display(Name ="Şifre")]
        public string Password { get; set; }

        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
