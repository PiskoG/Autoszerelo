using Autoszerelo.Contracts.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Autoszerelo.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    [HttpGet("me")]
    public ActionResult<CurrentUserResponse> GetCurrentUser()
    {
        return Ok(new CurrentUserResponse { Username = User.Identity?.Name ?? string.Empty });
    }    
}