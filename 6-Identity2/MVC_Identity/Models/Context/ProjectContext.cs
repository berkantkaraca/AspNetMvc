using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_Identity.Models.Constants;
using MVC_Identity.Models.Data;
using MVC_Identity.Models.Entities;

namespace MVC_Identity.Models.Context
{
    public class ProjectContext:IdentityDbContext<AppUser,AppUserRole,int>
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            base.OnConfiguring(optionsBuilder);

            var machineName = System.Environment.MachineName;
            var conn = ConnectionStringData.GetConnectionString(machineName);
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(conn);
        }

        //DBSets
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<AppUserRole>().HasData(AppRoles.UserRoles);
            builder.Entity<Category>().HasData(CategoryData.Categories);
            builder.Entity<Product>().HasData(ProductData.Products);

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
