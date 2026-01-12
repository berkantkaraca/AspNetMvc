using System.ComponentModel.DataAnnotations;//propertylerre ait validation işlemlerini gerçekleştimemize olanak sağlar. 


namespace MVC_Identity.Models.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage ="kullanıcı adı boş olamaz!")]
        public string Username { get; set; }




        [Required(ErrorMessage = "Email boş olamaz!")]
        [EmailAddress(ErrorMessage ="email formatında giriş yapın")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Şifre boş olamaz!")]
        public string Password { get; set; }



        [Required(ErrorMessage = "Şifre (Tekrar) boş olamaz!")]
        [Compare("Password",ErrorMessage ="Şifreler uyumsuz!")]
        public string ConfirmPassword { get; set; }
    }
}
