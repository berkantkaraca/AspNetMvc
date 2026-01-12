using Microsoft.EntityFrameworkCore;
using MVC_Identity.Models.DTOs;
using MVC_Identity.Models.Entities;
using MVC_Identity.Repositories.Abstracts;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Services.Concretes
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }

        public async Task<Category> AddAsync(Category category)
        {
            return await _categoryRepository.AddAsync(category);
        }

        public async Task UpdateAsync(Category category)
        {
            await _categoryRepository.UpdateAsync(category);
        }

        public async Task DeleteAsync(int id)
        {
            var categories = await _categoryRepository.GetAllAsync();
            var category = categories.FirstOrDefault(x => x.Id == id);

            if (category == null)
                throw new Exception("Category not found");

            await _categoryRepository.DeleteAsync(category);
        }

        public Task<List<CategoryListDto>> GetForListAsync()
        {
           return _categoryRepository.GetAll()
                .Include(c => c.ParentCategory)
                .Select(c => new CategoryListDto
           {
               Id = c.Id,
               ParentCategory = c.ParentCategory != null ? c.ParentCategory.Name : null,
               Name = c.Name,
               Description = c.Description
           }).ToListAsync();
        }
    }
}
