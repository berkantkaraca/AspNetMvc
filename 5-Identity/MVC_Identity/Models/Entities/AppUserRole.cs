using Microsoft.AspNetCore.Identity;

namespace MVC_Identity.Models.Entities
{
    public class AppUserRole:IdentityRole<int>
    {
        public string Description { get; set; }
    }
}
