using eCommmerce.Common.Constants;
using eCommmerce.Common.Enums;
using Microsoft.AspNetCore.Authorization;

namespace eCommmerce.Auth;

public static class PolicySetup
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(PolicyNames.CanManageProducts, policy =>
                policy.Requirements.Add(new PermissionRequirement(PermissionCode.ProductCreate)));

            options.AddPolicy(PolicyNames.CanVerifyOrders, policy =>
                policy.Requirements.Add(new PermissionRequirement(PermissionCode.OrderVerify)));

            options.AddPolicy(PolicyNames.CanApproveOrders, policy =>
                policy.Requirements.Add(new PermissionRequirement(PermissionCode.OrderApprove)));

            options.AddPolicy(PolicyNames.CanViewReports, policy =>
                policy.Requirements.Add(new PermissionRequirement(PermissionCode.ReportCreate)));

            options.AddPolicy(PolicyNames.CanManageUsers, policy =>
                policy.Requirements.Add(new PermissionRequirement(PermissionCode.UserManage)));
        });

        services.AddSingleton<IAuthorizationHandler, PermissionHandler>();

        return services;
    }
}
