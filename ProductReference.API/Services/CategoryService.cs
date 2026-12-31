
using ProductReference.API.Interfaces;
using ProductReference.Shared.Entities;

namespace ProductReference.API.Services;

public class CategoryService : ICategoryService
{
    private readonly IHttpContentService<List<Category>> _service;
    private readonly ILogger<CategoryService> _logger;
    private readonly string ContentUrl;

    public CategoryService(IHttpContentService<List<Category>> service, ILogger<CategoryService> logger, IConfiguration config)
    {
        _service = service;
        _logger = logger;
        ContentUrl = config["prContentUrl"] ?? string.Empty;
    }

    public async Task<bool> AddCategory(Category newCategory)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);
            allCategories.Add(newCategory);

            return await _service.PutContentToUrlAsync(ContentUrl, allCategories);
        }
        catch(Exception ex)
        {
            _logger.LogError("CategoryService.AddCategory threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<bool> DeleteCategoryById(int id)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);
            var categoryToDelete = allCategories.FirstOrDefault(c => c.Id == id);

            if(categoryToDelete != null)
            {
                allCategories.Remove(categoryToDelete);
                return await _service.PutContentToUrlAsync(ContentUrl, allCategories);
            }
            else
            {
                return false;
            }
        }
        catch(Exception ex)
        {
            _logger.LogError("CategoryService.DeleteCategoryById threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<List<Category>> GetAllCategories()
    {
        try
        {
            return await _service.GetContentFromUrlAsync(ContentUrl);
        }
        catch(Exception ex)
        {
            _logger.LogError("CategoryService.GetAllCategories threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<Category> GetCategoryById(int id)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            return allCategories.First(c => c.Id == id);
        }
        catch(Exception ex)
        {
            _logger.LogError("CategoryService.GetCategoryById threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<bool> UpdateCategoryById(int id, Category newCategory)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            allCategories[id] = newCategory;

            return await _service.PutContentToUrlAsync(ContentUrl, allCategories);
        }
        catch(Exception ex)
        {
            _logger.LogError("CategoryService.UpdateCategoryById threw an error {ex}", ex);
            throw;
        }
    }
}