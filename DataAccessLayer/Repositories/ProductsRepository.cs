using System.Linq.Expressions;
using DataAccessLayer.Entities;
using DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly ApplicationDbContext _context;

    public ProductsRepository(ApplicationDbContext context)
        => _context = context;

    public async Task<IEnumerable<Product>> GetProductsAsync()
        => await _context.Products.ToListAsync();

    public async Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> expression)
        => await _context.Products.FirstOrDefaultAsync(expression);

    public async Task<IEnumerable<Product>> GetProductsByConditionAsync(Expression<Func<Product, bool>> expression)
        => await _context.Products.Where(expression).ToListAsync();

    public async Task<Product?> AddProductAsync(Product product)
    {
        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> UpdateProductAsync(Product product)
    {
        Product? productToUpdate = await _context.Products.FirstOrDefaultAsync(x => x.ProductID == product.ProductID);

        if (productToUpdate is null)
            return null;

        productToUpdate.ProductName = product.ProductName;
        productToUpdate.QuantityInStock = product.QuantityInStock;
        productToUpdate.UnitPrice = product.UnitPrice;
        productToUpdate.Category = product.Category;

        await _context.SaveChangesAsync();

        return productToUpdate;
    }

    public async Task<bool> DeleteProductAsync(Guid productID)
    {
        Product? product = await _context.Products.FirstOrDefaultAsync(x => x.ProductID == productID);

        if (product is null)
            return false;

        _context.Remove(product);

        await _context.SaveChangesAsync();

        return true;
    }
}