using System.Linq.Expressions;
using BusinessLogicLayer.DTOs;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.ServiceContracts;

public interface IProductsService
{
    Task<List<ProductResponse>> GetProductsAsync();
    Task<List<ProductResponse>> GetProductsByConditionAsync(Expression<Func<Product, bool>> expression);
    Task<ProductResponse?> GetProductByConditionAsync(Expression<Func<Product, bool>> expression);
    Task<ProductResponse?> AddProductAsync(ProductAddRequest request);
    Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest request);
    Task<bool> DeleteProductAsync(Guid productID);
}