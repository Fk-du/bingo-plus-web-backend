using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.ClaimFeature.GetClaimsByGame;

public sealed class GetClaimsByGameEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/games/{gameId:guid}/claims", async (
            Guid gameId,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetClaimsByGameRequest, GetClaimsByGameResponse>();
            var result = await handler.HandleAsync(new GetClaimsByGameRequest(gameId), ct);
            return Results.Ok(result);
        })
        .WithTags("Claims")
        .WithName("GetClaimsByGame")
        .RequireAuthorization()
        .Produces<GetClaimsByGameResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
