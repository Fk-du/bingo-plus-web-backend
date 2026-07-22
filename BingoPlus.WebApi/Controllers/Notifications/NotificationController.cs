using System.Security.Claims;
using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.NotificationFeature.GetNotifications;
using BingoPlus.Application.Features.NotificationFeature.MarkAllRead;
using BingoPlus.Application.Features.NotificationFeature.MarkAsRead;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Notifications;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationController(
    IHandler<GetNotificationsRequest, Result<IEnumerable<NotificationResponse>>> getNotificationsHandler,
    IHandler<MarkAsReadRequest, Result> markAsReadHandler,
    IHandler<MarkAllReadRequest, Result> markAllReadHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<NotificationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var result = await getNotificationsHandler.HandleAsync(
            new GetNotificationsRequest(userId.Value), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return Unauthorized(ToProblemDetails(result.Error));
    }

    [HttpPut("{id:guid}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken ct)
    {
        var result = await markAsReadHandler.HandleAsync(new MarkAsReadRequest(id), ct);
        if (result.IsSuccess) return NoContent();
        return NotFound(ToProblemDetails(result.Error));
    }

    [HttpPut("read-all")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var result = await markAllReadHandler.HandleAsync(
            new MarkAllReadRequest(userId.Value), ct);
        if (result.IsSuccess) return NoContent();
        return Unauthorized(ToProblemDetails(result.Error));
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (claim is not null && Guid.TryParse(claim.Value, out var userId))
            return userId;
        return null;
    }

    private static ProblemDetails ToProblemDetails(Error error) => new()
    {
        Title = error.Description ?? error.Code,
        Status = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        },
        Detail = error.Description
    };
}
