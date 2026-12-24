using TruckTracker.API.Extensions;
using TruckTracker.Core.Constants;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;

namespace TruckTracker.API.Middleware;

public class MustChangePasswordMiddleware(RequestDelegate next)
{
    private static readonly string[] AllowedPaths =
    [
        "/api/auth/change-password",
        "/api/auth/me"
    ];

    public async Task InvokeAsync(HttpContext context, IUserRepository users)
    {
        var flagged = context.User.Identity?.IsAuthenticated == true
            && context.User.HasClaim(AppClaims.MustChangePassword, "true");

        if (flagged && !AllowedPaths.Any(p => context.Request.Path.Equals(p, StringComparison.OrdinalIgnoreCase)))
        {
            var user = await users.GetByIdAsync(context.User.GetUserId());
            if (user is not null && user.MustChangePassword)
                throw new ForbiddenException(
                    "You must change your temporary password before using the system.");
        }

        await next(context);
    }
}
