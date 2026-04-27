using Microsoft.AspNetCore.Mvc;
using SellHelper.Application.Common;

namespace SellHelper.Api.Common;

[ApiController]
public abstract class ApiBase : ControllerBase
{
    protected Guid CurrentUserId
    {
        get
        {
            var current = HttpContext.RequestServices.GetRequiredService<ICurrentUser>();
            return current.UserId
                ?? throw new UnauthorizedAccessException("User is not authenticated.");
        }
    }

    protected ActionResult ToActionResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => NotFound(new { error = result.Error, code = result.ErrorCode }),
            "VALIDATION" or "INVALID_CREDENTIALS" or "EMAIL_EXISTS" =>
                BadRequest(new { error = result.Error, code = result.ErrorCode }),
            "ACCOUNT_INACTIVE" => StatusCode(StatusCodes.Status403Forbidden,
                new { error = result.Error, code = result.ErrorCode }),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                new { error = result.Error, code = result.ErrorCode })
        };
    }

    protected ActionResult ToActionResult(Result result)
    {
        if (result.IsSuccess) return NoContent();
        return result.ErrorCode switch
        {
            "NOT_FOUND" => NotFound(new { error = result.Error, code = result.ErrorCode }),
            "VALIDATION" => BadRequest(new { error = result.Error, code = result.ErrorCode }),
            _ => StatusCode(StatusCodes.Status500InternalServerError,
                new { error = result.Error, code = result.ErrorCode })
        };
    }
}
