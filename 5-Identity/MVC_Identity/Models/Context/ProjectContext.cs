using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_Identity.Models.Entities;

namespace MVC_Identity.Models.Context
{
    public class ProjectContext:IdentityDbContext<AppUser,AppUserRole,int>
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer("server=DESKTOP-J4PTH70;database=IdentityDB;uid=sa;pwd=123;TrustServerCertificate=True;");
            //optionsBuilder.UseSqlServer("server=.;database=IdentityDB;uid=sa;pwd=123;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }

    



        //DBSets
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<Product>()
                 .Property(p => p.Price)
                 .HasPrecision(18, 2);

            builder.Entity<Product>()
                .Property(p => p.PriceWithVAT)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            builder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice)
                .HasPrecision(18, 2);

            base.OnModelCreating(builder);
        }

    }
}
