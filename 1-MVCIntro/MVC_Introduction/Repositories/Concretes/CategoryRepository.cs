using MVC_Introduction.Models.Entities;
using MVC_Introduction.Repositories.Abstracts;
using MVC_Introduction.Utils;

namespace MVC_Introduction.Repositories.Concretes
{
    public class CategoryRepository : ICategoryRepository
    {

       



        public List<Category> GetCategories()
        {
            //Orijinal Kategoriler
            return DatabaseSingleton.Context.Categories.ToList();
        }
    }
}
