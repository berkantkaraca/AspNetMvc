using MVC_Identity.Models.Entities;

namespace MVC_Identity.Models.Constants
{
    public static class AppRoles
    {
        public const string User = "User";
        public const string Admin = "Admin";
        public const string Hr = "HR";
        public const string Accounter = "Accounter";

        //Seed Data
        public static List<AppUserRole> UserRoles = new List<AppUserRole>
        {
            new AppUserRole
            {
                Id = 1,
                Name="User",
                NormalizedName=User.ToUpper(),
                Description="Kullanıcı Rolü",
                ConcurrencyStamp="user-role"
            },
            new AppUserRole
            {
                Id = 2,
                Name="Admin",
                NormalizedName=Admin.ToUpper(),
                Description="Admin Rolü",
                 ConcurrencyStamp="admin-role"
            },
            new AppUserRole
            {
                Id = 3,
                Name="Accounter",
                NormalizedName=Accounter.ToUpper(),
                Description="Muhasebe Rolü",
                 ConcurrencyStamp="accounter-role"
            },
            new AppUserRole
            {
                Id = 4,
                Name="HR",
                NormalizedName=Hr.ToUpper(),
                Description="İnsan kaynakları Rolü",
                 ConcurrencyStamp="hr-role"
            },
        };

    }
}
