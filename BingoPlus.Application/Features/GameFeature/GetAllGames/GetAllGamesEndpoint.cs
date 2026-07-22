using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.GetAllGames;

public sealed class GetAllGamesEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/games", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetAllGamesRequest, List<GetAllGamesResponse>>();
            var result = await handler.HandleAsync(new GetAllGamesRequest(), ct);
            return Results.Ok(result);
        })
        .WithTags("Games")
        .WithName("GetAllGames")
        .RequireAuthorization()
        .Produces<List<GetAllGamesResponse>>();
    }
}
