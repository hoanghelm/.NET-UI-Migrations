using eCommmerce.DataAccess.Interfaces;
using eCommmerce.DataAccess.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace eCommmerce.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services)
    {
        services.AddSingleton<IProductRepository, MockProductRepository>();
        return services;
    }
}
