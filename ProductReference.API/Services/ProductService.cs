
using ProductReference.API.Interfaces;
using ProductReference.Shared.Entities;

namespace ProductReference.API.Services;

public class ProductService : IProductService
{
    private readonly IHttpContentService<List<Category>> _service;
    private readonly ILogger<ProductService> _logger;
    private readonly string ContentUrl;

    public ProductService(IHttpContentService<List<Category>> service, ILogger<ProductService> logger, IConfiguration config)
    {
        _service = service;
        _logger = logger;
        ContentUrl = config["prContentUrl"] ?? string.Empty;
    }

    public async Task<bool> AddProductByCategoryId(int id, Product newProduct)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            allCategories.ForEach(c => { if(c.Id == id){ c.Products.Add(newProduct); } });

            return await _service.PutContentToUrlAsync(ContentUrl, allCategories);
        }
        catch(Exception ex)
        {
            _logger.LogError("ProductService.AddProductByCategoryId threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<bool> DeleteProductById(int id)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            // Finding product to delete in category list or assigning null if no product found
            Product? productToDelete = null;
            int productToDeleteCategory = -1;
            int currentCategoryIndex = 0;
            foreach(var category in allCategories)
            {
                var productToDeleteOrNull = category.Products.FirstOrDefault(p => p.Id == id);
                productToDelete = productToDeleteOrNull;
                productToDeleteCategory = productToDeleteOrNull == null ? productToDeleteCategory : currentCategoryIndex;
                currentCategoryIndex += 1;

                if(productToDelete != null)
                {
                    break;
                }
            }

            if(productToDelete != null && productToDeleteCategory != -1)
            {
                allCategories[productToDeleteCategory].Products.Remove(productToDelete);
                return await _service.PutContentToUrlAsync(ContentUrl, allCategories);
            }
            else
            {
                return false;
            }
        }
        catch(Exception ex)
        {
            _logger.LogError("ProductService.DeleteProductById threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<Product> GetProductById(int id)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            Product? product = null;
            foreach(var category in allCategories)
            {
                product = category.Products.FirstOrDefault(p => p.Id == id);

                if(product != null)
                {
                    break;
                }
            }

            return product ?? throw new FileNotFoundException($"Product with id {id} not found");
        }
        catch(Exception ex)
        {
            _logger.LogError("ProductService.GetProductById threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<List<Product>> GetProductsByCategoryId(int id)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            return allCategories.First(c => c.Id == id).Products;
        }
        catch(Exception ex)
        {
            _logger.LogError("ProductService.GetProductsByCategoryId threw an error {ex}", ex);
            throw;
        }
    }

    public async Task<bool> UpdateProductById(int id, Product newProduct)
    {
        try
        {
            var allCategories = await _service.GetContentFromUrlAsync(ContentUrl);

            int productToUpdateCategory = -1;
            int currentCategoryIndex = 0;
            foreach(var category in allCategories)
            {
                var productToUpdateOrNull = category.Products.FirstOrDefault(p => p.Id == id);
                productToUpdateCategory = productToUpdateOrNull == null ? productToUpdateCategory : currentCategoryIndex;
                currentCategoryIndex += 1;
            }

            if(productToUpdateCategory != -1)
            {
                allCategories[productToUpdateCategory].Products.ForEach(p => p = p.Id == id ? p = newProduct : p);
                return await _service.PutContentToUrlAsync(ContentUrl, allCategories);
            }
            else
            {
                return false;
            }
        }
        catch(Exception ex)
        {
            _logger.LogError("ProductService.UpdateProductById threw an error {ex}", ex);
            throw;
        }
    }
}