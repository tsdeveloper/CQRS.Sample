using CQRS.Sample.Application.Shared;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Sample.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApiControllerBase : ControllerBase
{
    protected IActionResult HandleResult<TSuccess>(Either<TSuccess, Error> result,
        Func<TSuccess, ActionResult> successFunc) => result.Match(successFunc, HandleError);

    private IActionResult HandleError(Error error) => error switch
    {
        _ when error.Code.EndsWith("NotFound") => NotFound(error),
        _ when error.Code.EndsWith("InvalidPrice") => BadRequest(error),
        _ => BadRequest(error)
    };
}