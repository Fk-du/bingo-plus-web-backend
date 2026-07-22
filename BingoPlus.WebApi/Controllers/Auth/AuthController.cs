using System.Security.Claims;
using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.AuthFeature.Login;
using BingoPlus.Application.Features.AuthFeature.Me;
using BingoPlus.Application.Features.AuthFeature.Register;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IHandler<RegisterRequest, RegisterResponse> registerHandler,
    IHandler<LoginRequest, LoginResponse> loginHandler,
    IHandler<MeRequest, UserResponse> meHandler) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct)
    {
        var result = await registerHandler.HandleAsync(request, ct);
        return Ok(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var result = await loginHandler.HandleAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var result = await meHandler.HandleAsync(new MeRequest(userId.Value), ct);
        return Ok(result);
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (claim is not null && Guid.TryParse(claim.Value, out var userId))
            return userId;
        return null;
    }
}
