using System.Security.Claims;
using SellHelper.Application.Common;

namespace SellHelper.Api.Common;

public class CurrentUser : ICurrentUser
{
    public CurrentUser(IHttpContextAccessor accessor)
    {
        var user = accessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated == true)
        {
            IsAuthenticated = true;
            Email = user.FindFirstValue(ClaimTypes.Email);
            var sub = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(sub, out var id)) UserId = id;
        }
    }

    public Guid? UserId { get; }
    public string? Email { get; }
    public bool IsAuthenticated { get; }
}
