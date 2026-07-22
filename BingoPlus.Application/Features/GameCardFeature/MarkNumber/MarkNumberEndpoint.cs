using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameCardFeature.MarkNumber;

public sealed class MarkNumberEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/games/{gameId:guid}/cards/{cardId:guid}/mark", async (
            Guid gameId,
            Guid cardId,
            MarkNumberRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<MarkNumberRequest, MarkNumberResponse>();
            var result = await handler.HandleAsync(request with { GameId = gameId, CardId = cardId }, ct);
            return Results.Ok(result);
        })
        .WithTags("GameCards")
        .WithName("MarkNumber")
        .RequireAuthorization()
        .Produces<MarkNumberResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
