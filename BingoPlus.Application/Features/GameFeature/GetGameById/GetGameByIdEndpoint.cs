using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.GetGameById;

public sealed class GetGameByIdEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/games/{id:guid}", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetGameByIdRequest, GetGameByIdResponse>();
            var result = await handler.HandleAsync(new GetGameByIdRequest(id), ct);
            return Results.Ok(result);
        })
        .WithTags("Games")
        .WithName("GetGameById")
        .RequireAuthorization()
        .Produces<GetGameByIdResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
