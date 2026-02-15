using eCommmerce.BusinessLogics.EF.DTOs.Products;
using eCommmerce.BusinessLogics.EF.DTOs.Users;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.BusinessLogics.EF.Services;
using eCommmerce.BusinessLogics.EF.Validators;
using eCommmerce.BusinessLogics.EF.Workflow;
using eCommmerce.BusinessLogics.EF.Workflow.Steps;
using eCommmerce.DataAccess.EF;
using Microsoft.Extensions.DependencyInjection;

namespace eCommmerce.BusinessLogics.EF;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogicsEF(this IServiceCollection services, string connectionString)
    {
        services.AddDataAccessEF(connectionString);

        services.AddMemoryCache();

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderWorkflowService, OrderWorkflowService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IApiKeyService, ApiKeyService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IReportService, ReportService>();

        services.AddSingleton<ICacheManager, CacheManager>();
        services.AddHostedService(sp => (CacheManager)sp.GetRequiredService<ICacheManager>());

        services.AddScoped<IValidator<CreateProductDto>, CreateProductValidator>();
        services.AddScoped<IValidator<UpdateProductDto>, UpdateProductValidator>();
        services.AddScoped<IValidator<RegisterDto>, RegisterValidator>();

        services.AddScoped<IWorkflowStep, VerifyOrderStep>();
        services.AddScoped<IWorkflowStep, ApproveOrderStep>();
        services.AddScoped<IWorkflowStep, RejectOrderStep>();

        return services;
    }
}
