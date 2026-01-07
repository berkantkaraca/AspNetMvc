using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Data;
using MVC_Introduction.Models.Entities;

namespace MVC_Introduction.Models.Context
{
    public class ProjectContext:DbContext
    {

        public ProjectContext()
        {
            
        }


        //Dbset
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Connectionstring
            string fatihConnection = "server=DESKTOP-J4PTH70;database=VakifBankMVCIntro;uid=sa;pwd=123;TrustServerCertificate=True;";


           //daha önce vertiabanı yapıladırılmamış ise
           if(!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(fatihConnection);




            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasData(CategoryData.Categories);
            base.OnModelCreating(modelBuilder);
        }

    }
}
