using System.Security.Claims;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Services;

public class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public int? UserId
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : null;
        }
    }
}
