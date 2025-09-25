using Helsi.Shared;
using Microsoft.AspNetCore.Mvc;

namespace Helsi.Api.Controllers.Base;

public abstract class BaseController : ControllerBase
{
    protected IActionResult HandleFailResult(Result result)
    {
        return result.Error.Type switch
        {
            ErrorType.Validation => BadRequest(result.Error),
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.AccessDenied => StatusCode(StatusCodes.Status403Forbidden, result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            _ => BadRequest(result.Error)
        };
    }
}