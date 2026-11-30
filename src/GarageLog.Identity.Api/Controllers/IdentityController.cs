using GarageLog.Application.Abstractions;
using GarageLog.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GarageLog.Identity.Api.Controllers;

[ApiController]
[Route("api/identity")]
public sealed class IdentityController : ControllerBase
{
    private readonly IRequestDispatcher dispatcher;

    public IdentityController(IRequestDispatcher dispatcher)
    {
        this.dispatcher = dispatcher;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Register(CreateUserRequest request, CancellationToken cancellationToken    ) {
        var result = await dispatcher.SendAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AccessTokenResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await dispatcher.SendAsync(request, cancellationToken);
        return Ok(result);
    }
}
