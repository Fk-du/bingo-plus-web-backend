using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.NotificationFeature.MarkAsRead;

public sealed class MarkAsReadEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/notifications/{id:guid}/read", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<MarkAsReadRequest, Result>();
            var result = await handler.HandleAsync(new MarkAsReadRequest(id), ct);
            return result.Match(
                () => Results.NoContent(),
                error => Results.NotFound(new { error.Code, error.Description }));
        })
        .WithTags("Notifications")
        .WithName("MarkAsRead")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
