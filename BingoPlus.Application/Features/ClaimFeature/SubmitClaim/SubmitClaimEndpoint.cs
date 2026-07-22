using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.ClaimFeature.SubmitClaim;

public sealed class SubmitClaimEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/games/{gameId:guid}/claims", async (
            Guid gameId,
            SubmitClaimRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<SubmitClaimRequest, SubmitClaimResponse>();
            var result = await handler.HandleAsync(request with { GameId = gameId }, ct);
            return Results.Ok(result);
        })
        .WithTags("Claims")
        .WithName("SubmitClaim")
        .RequireAuthorization()
        .Produces<SubmitClaimResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
