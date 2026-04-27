using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SellHelper.Application.Common;

namespace SellHelper.Api.Middlewares;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
public class RequireActiveSubscriptionAttribute : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var current = context.HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
        if (!current.IsAuthenticated || current.UserId is null)
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var guard = context.HttpContext.RequestServices.GetRequiredService<SubscriptionGuard>();
        if (!await guard.HasActiveAccessAsync(current.UserId.Value))
        {
            context.Result = new ObjectResult(new
            {
                error = "Active subscription required.",
                code = "SUBSCRIPTION_REQUIRED"
            })
            {
                StatusCode = StatusCodes.Status402PaymentRequired
            };
        }
    }
}
