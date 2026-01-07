using MVC_Introduction.Data;
using MVC_Introduction.Models.Entities;
using MVC_Introduction.Repositories.Abstracts;

namespace MVC_Introduction.Repositories.Concretes
{
    public class FakeCategoryRepository : ICategoryRepository
    {
        public List<Category> GetCategories()
        {
            //Test amaçlı kullanılacak kategoriler
            return CategoryData.FakeCategories.ToList();
        }
    }
}
