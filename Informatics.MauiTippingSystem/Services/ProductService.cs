using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Exceptions;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiTippingSystem.Services;

public class ProductService : IProductService
{
    private readonly TippingSystemContext _context;

    public ProductService(TippingSystemContext context)
    {
        _context = context;
    }



        public async Task<Product> SaveProductAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }



    public async Task<Product> DeleteProductAsync(int ProductId)
    {
        var product = await _context.Products.FindAsync(ProductId);
        if (product == null)
        {

            throw new NotFoundException("Product not found");
       
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return product;
    }


public async Task<Product> GetProductAsync(int productId)
{
    var product = await _context.Products.FindAsync(productId);
    if (product == null)
    {
        throw new NotFoundException($"Product with ID {productId} not found.");
    }
    return product;
}



    public async Task<IEnumerable<Product>> GetProductsAsync()
    {
        return await _context.Products.ToListAsync();
    }





    public async Task<Product> UpdateProductAsync(Product product)
    {
        _context.Entry(product).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return product;
    }
}
