using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.CreateGame;

public sealed class CreateGameEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/games", async (
            CreateGameRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<CreateGameRequest, CreateGameResponse>();
            var result = await handler.HandleAsync(request, ct);
            return Results.Created($"/api/games/{result.Id}", result);
        })
        .WithTags("Games")
        .WithName("CreateGame")
        .RequireAuthorization()
        .Produces<CreateGameResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
