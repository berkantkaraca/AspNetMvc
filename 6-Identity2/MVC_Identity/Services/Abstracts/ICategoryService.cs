using MVC_Identity.Models.DTOs;
using MVC_Identity.Models.Entities;

namespace MVC_Identity.Services.Abstracts
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
        Task<List<CategoryListDto>> GetForListAsync();

    }
}
