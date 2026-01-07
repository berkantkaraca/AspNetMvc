using MVC_Introduction.Models.Entities;

namespace MVC_Introduction.Repositories.Abstracts
{
    public interface ICategoryRepository
    {
        //GetCategories
        public List<Category> GetCategories();
    }
}
