using DefineClientClean.Application.Commands.Auth.Login;
using DefineClientClean.DTOs;
using DefineClientClean.Application.Commands.Auth.Login;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DefineClientClean.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password);

        var response = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(response);
    }
}