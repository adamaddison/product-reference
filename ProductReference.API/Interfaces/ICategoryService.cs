
using ProductReference.Shared.Entities;

namespace ProductReference.API.Interfaces;

public interface ICategoryService
{
    public Task<List<Category>> GetAllCategories();
    public Task<Category> GetCategoryById(int id);
    public Task<bool> UpdateCategoryById(int id, Category newCategory);
    public Task<bool> AddCategory(Category newCategory);
    public Task<bool> DeleteCategoryById(int id);
}