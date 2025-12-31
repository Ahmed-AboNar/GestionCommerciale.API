using Microsoft.AspNetCore.Authorization;

namespace GestionCommerciale.Infrastructure.Security;

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User == null) return Task.CompletedTask;

        // Check for specific permission claim
        var permissions = context.User.Claims.Where(x => x.Type == "Permission" || x.Type == "permission")
                                            .Select(x => x.Value);

        if (permissions.Any(x => x == requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
