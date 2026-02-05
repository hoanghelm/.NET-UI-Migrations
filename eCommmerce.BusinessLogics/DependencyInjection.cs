using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.BusinessLogics.Interfaces;
using eCommmerce.BusinessLogics.Services;
using eCommmerce.BusinessLogics.Validators;
using eCommmerce.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace eCommmerce.BusinessLogics;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogics(this IServiceCollection services)
    {
        services.AddDataAccess();

        services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
        services.AddScoped<IValidator<UpdateProductDto>, UpdateProductValidator>();

        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
