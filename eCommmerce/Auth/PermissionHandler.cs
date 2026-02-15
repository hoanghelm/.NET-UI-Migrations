using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authorization;

namespace eCommmerce.Auth;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.HasClaim(AppConstants.PermissionClaimType, requirement.PermissionCode))
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}
