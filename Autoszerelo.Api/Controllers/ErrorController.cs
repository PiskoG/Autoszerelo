using Autoszerelo.Api.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Autoszerelo.Api.Controllers;

[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
[AllowAnonymous]
public class ErrorController : ControllerBase
{
    [Route("/error")]
    public IActionResult HandleError()
    {
        var exception = HttpContext.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is EntityNotFoundException)
        {
            return Problem(detail: exception.Message, 
                statusCode: StatusCodes.Status404NotFound);
        }
        if (exception is BusinessRuleException)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        return Problem(detail: exception?.Message);
    }
}
