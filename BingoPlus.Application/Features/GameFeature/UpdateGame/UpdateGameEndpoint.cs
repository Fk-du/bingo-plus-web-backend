using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.UpdateGame;

public sealed class UpdateGameEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/games/{id:guid}", async (
            Guid id,
            UpdateGameRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<UpdateGameRequest, UpdateGameResponse>();
            var result = await handler.HandleAsync(request with { Id = id }, ct);
            return Results.Ok(result);
        })
        .WithTags("Games")
        .WithName("UpdateGame")
        .RequireAuthorization()
        .Produces<UpdateGameResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
