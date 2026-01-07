using Microsoft.EntityFrameworkCore;
using MVC_DataTransfer.Configurations;
using MVC_DataTransfer.Models.Entities;

namespace MVC_DataTransfer.Context
{
    public class MyContext:DbContext
    {
        public MyContext(DbContextOptions<MyContext>opt):base(opt)
        {

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProductConfiguration());
        }




        public DbSet<Product> Products { get; set; }
            
            
            
    }
}
