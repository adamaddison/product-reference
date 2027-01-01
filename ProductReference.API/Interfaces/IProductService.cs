
using ProductReference.Shared.Entities;

namespace ProductReference.API.Interfaces;

public interface IProductService
{
    public Task<List<Product>> GetProductsByCategoryId(int id);
    public Task<Product> GetProductById(int id);
    public Task<bool> UpdateProductById(int id, Product newProduct);
    public Task<bool> AddProductByCategoryId(int id, Product newProduct);
    public Task<bool> DeleteProductById(int id);
}