using BusinessLogicLayer.Mappers;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Services;
using BusinessLogicLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer;

public static class BusinessLogicLayerServiceRegisteration
{
    public static IServiceCollection AddBusinessLogicLayerServices(this IServiceCollection services)
    {
        services.AddScoped<IProductsService, ProductsService>();
        services.AddAutoMapper(configs =>
        {
            configs.AddProfile<ProductAddRequestToProductMappingProfile>();
            configs.AddProfile<ProductUpdateRequestToProductMappingProfile>();
            configs.AddProfile<ProductToProductResponseMappingProfile>();
        });

        services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();

        return services;
    }
}