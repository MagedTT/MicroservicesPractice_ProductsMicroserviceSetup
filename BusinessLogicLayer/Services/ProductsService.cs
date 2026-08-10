using System.Linq.Expressions;
using AutoMapper;
using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.ServiceContracts;
using DataAccessLayer.Entities;
using DataAccessLayer.Exceptions;
using DataAccessLayer.RepositoryContracts;
using FluentValidation;
using FluentValidation.Results;

namespace BusinessLogicLayer.Services;

public class ProductsService : IProductsService
{
    private readonly IValidator<ProductAddRequest> _productAddRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _productUpdateRequestValidator;
    private readonly IMapper _mapper;
    private readonly IProductsRepository _productsRepository;

    public ProductsService(
        IValidator<ProductAddRequest> productAddRequestValidator, IValidator<ProductUpdateRequest> productUpdateRequestValidator, IMapper mapper, IProductsRepository productsRepository)
    {
        _productAddRequestValidator = productAddRequestValidator;
        _productUpdateRequestValidator = productUpdateRequestValidator;
        _mapper = mapper;
        _productsRepository = productsRepository;
    }

    public async Task<ProductResponse?> GetProductByConditionAsync(Expression<Func<Product, bool>> expression)
    {
        Product? product = await _productsRepository.GetProductByConditionAsync(expression);

        if (product is null)
            return null;

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<List<ProductResponse>> GetProductsAsync()
    {
        IEnumerable<Product> products = await _productsRepository.GetProductsAsync();

        IEnumerable<ProductResponse> productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products).ToList();

        return productResponses.ToList();
    }

    public async Task<List<ProductResponse>> GetProductsByConditionAsync(Expression<Func<Product, bool>> expression)
    {
        IEnumerable<Product> products = await _productsRepository.GetProductsByConditionAsync(expression);

        IEnumerable<ProductResponse> response = _mapper.Map<IEnumerable<ProductResponse>>(products);

        return response.ToList();
    }

    public async Task<ProductResponse?> AddProductAsync(ProductAddRequest request)
    {
        if (request is null)
            throw new ProductNotFoundException("Product Not Found");

        ValidationResult validationResult = await _productAddRequestValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        Product product = _mapper.Map<Product>(request);

        Product? addedProduct = await _productsRepository.AddProductAsync(product);

        ProductResponse productResponse = _mapper.Map<ProductResponse>(addedProduct);

        return productResponse;
    }

    public async Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest request)
    {
        ValidationResult validationResult = await _productUpdateRequestValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        Product? productExists = await _productsRepository.GetProductByConditionAsync(x => x.ProductID == request.ProductID);

        if (productExists is null)
            throw new ProductNotFoundException("Product Not Found");

        Product product = _mapper.Map<Product>(request);

        Product? updatedProduct = await _productsRepository.UpdateProductAsync(product);

        ProductResponse productResponse = _mapper.Map<ProductResponse>(updatedProduct);

        return productResponse;
    }

    public async Task<bool> DeleteProductAsync(Guid productID)
    {
        bool response = await _productsRepository.DeleteProductAsync(productID);

        return response;
    }
}