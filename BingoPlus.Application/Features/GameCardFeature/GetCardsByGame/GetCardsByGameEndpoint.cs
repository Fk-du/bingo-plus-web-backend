using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameCardFeature.GetCardsByGame;

public sealed class GetCardsByGameEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/games/{gameId:guid}/cards", async (
            Guid gameId,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetCardsByGameRequest, GetCardsByGameResponse>();
            var result = await handler.HandleAsync(new GetCardsByGameRequest(gameId, Guid.Empty), ct);
            return Results.Ok(result);
        })
        .WithTags("GameCards")
        .WithName("GetCardsByGame")
        .RequireAuthorization()
        .Produces<GetCardsByGameResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
