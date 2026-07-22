using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.StartGame;

public sealed class StartGameEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/games/{id:guid}/start", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<StartGameRequest, StartGameResponse>();
            var result = await handler.HandleAsync(new StartGameRequest(id), ct);
            return Results.Ok(result);
        })
        .WithTags("Games")
        .WithName("StartGame")
        .RequireAuthorization()
        .Produces<StartGameResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
