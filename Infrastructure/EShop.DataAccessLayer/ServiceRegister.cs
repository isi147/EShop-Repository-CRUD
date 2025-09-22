using EShop.Application.Repositories.CategoryRepositories;
using EShop.Application.Repositories.ProductRepositories;
using EShop.DataAccessLayer.Respositories.CategoryRepositories;
using EShop.DataAccessLayer.Respositories.ProductRepositories;
using EShop.Domain.Entities.Concretes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EShop.DataAccessLayer;

public static class ServiceRegister
{
    public static void AddDataAccessLayerServices(this IServiceCollection services)
    {
        services.AddDbContext<EShopDbContext>(options =>
        {
            ConfigurationBuilder configurationBuilder = new();
            var builder = configurationBuilder.AddJsonFile("appsettings.json").Build();
            options.UseLazyLoadingProxies().UseSqlServer(builder.GetConnectionString("DefaultConnection"));
        });


        services.AddScoped<IProductWriteRepository<Product>, ProductWriteRepository>();
        services.AddScoped<IProductReadRepository<Product>, ProductReadRepository>();
        services.AddScoped<ICategoryWriteRepository<Category>, CategoryWriteRepository>();
        services.AddScoped<ICategoryReadRepository<Category>, CategoryReadRepository>();

    }
}
