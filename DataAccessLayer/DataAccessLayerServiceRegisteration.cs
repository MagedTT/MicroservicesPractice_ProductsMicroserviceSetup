using DataAccessLayer.Repositories;
using DataAccessLayer.RepositoryContracts;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccessLayer;

public static class DataAccessLayerServiceRegisteration
{
    public static IServiceCollection AddDataAccessLayerServices(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(Environment.GetEnvironmentVariable("ProductsMicroservice_ConnectionString")));

        services.AddScoped<IProductsRepository, ProductsRepository>();
        return services;
    }
}