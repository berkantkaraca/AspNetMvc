using Microsoft.AspNetCore.Identity;

namespace MVC_Identity.Models.Entities
{
    public class AppUser:IdentityUser<int>
    {

        public string Address { get; set; }



    }
}
