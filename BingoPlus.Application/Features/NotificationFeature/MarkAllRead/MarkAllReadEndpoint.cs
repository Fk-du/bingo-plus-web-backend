using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions;
using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.NotificationFeature.MarkAllRead;

public sealed class MarkAllReadEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/notifications/read-all", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                ?? httpContext.User.FindFirst("sub");

            if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return Results.Unauthorized();

            var handler = httpContext.ResolveHandler<MarkAllReadRequest, Result>();
            var result = await handler.HandleAsync(new MarkAllReadRequest(userId), ct);
            return result.Match(
                () => Results.NoContent(),
                error => Results.BadRequest(new { error.Code, error.Description }));
        })
        .WithTags("Notifications")
        .WithName("MarkAllRead")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
