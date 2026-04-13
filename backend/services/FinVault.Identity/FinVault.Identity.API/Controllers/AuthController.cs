using FinVault.Identity.Application.Commands.Login;
using FinVault.Identity.Application.Commands.RefreshToken;
using FinVault.Identity.Application.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FinVault.Identity.API.Controllers;

[ApiController]
[Route("api/identity")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
}
