using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions;
using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.NotificationFeature.GetNotifications;

public sealed class GetNotificationsEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/notifications", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                ?? httpContext.User.FindFirst("sub");

            if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return Results.Unauthorized();

            var handler = httpContext.ResolveHandler<GetNotificationsRequest, Result<IEnumerable<NotificationResponse>>>();
            var result = await handler.HandleAsync(new GetNotificationsRequest(userId), ct);
            return result.Match(
                notifications => Results.Ok(notifications),
                error => Results.BadRequest(new { error.Code, error.Description }));
        })
        .WithTags("Notifications")
        .WithName("GetNotifications")
        .RequireAuthorization()
        .Produces<IEnumerable<NotificationResponse>>()
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
