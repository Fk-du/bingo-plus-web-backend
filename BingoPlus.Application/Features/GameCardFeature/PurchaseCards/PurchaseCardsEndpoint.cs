using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameCardFeature.PurchaseCards;

public sealed class PurchaseCardsEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/games/{gameId:guid}/cards", async (
            Guid gameId,
            PurchaseCardsRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<PurchaseCardsRequest, PurchaseCardsResponse>();
            var result = await handler.HandleAsync(request with { GameId = gameId }, ct);
            return Results.Ok(result);
        })
        .WithTags("GameCards")
        .WithName("PurchaseCards")
        .RequireAuthorization()
        .Produces<PurchaseCardsResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
