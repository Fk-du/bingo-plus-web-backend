using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.ClaimFeature.ApproveClaim;

public sealed class ApproveClaimEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/claims/{id:guid}/approve", async (
            Guid id,
            ApproveClaimRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<ApproveClaimRequest, ApproveClaimResponse>();
            var result = await handler.HandleAsync(request with { Id = id }, ct);
            return Results.Ok(result);
        })
        .WithTags("Claims")
        .WithName("ApproveClaim")
        .RequireAuthorization()
        .Produces<ApproveClaimResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
