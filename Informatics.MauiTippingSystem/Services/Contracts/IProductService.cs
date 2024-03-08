using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;

public interface IProductService
{
Task<IEnumerable<Product>> GetProductsAsync();
 Task<Product> GetProductAsync(string name);
 Task<Product> SaveProductAsync(Product product);
 Task<Product> UpdateProductAsync(Product product);
 Task<Product> DeleteProductAsync(string name);
}
