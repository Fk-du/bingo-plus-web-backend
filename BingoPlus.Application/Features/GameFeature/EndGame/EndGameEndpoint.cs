using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.EndGame;

public sealed class EndGameEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/games/{id:guid}/end", async (
            Guid id,
            EndGameRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<EndGameRequest, EndGameResponse>();
            var result = await handler.HandleAsync(request with { Id = id }, ct);
            return Results.Ok(result);
        })
        .WithTags("Games")
        .WithName("EndGame")
        .RequireAuthorization()
        .Produces<EndGameResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
