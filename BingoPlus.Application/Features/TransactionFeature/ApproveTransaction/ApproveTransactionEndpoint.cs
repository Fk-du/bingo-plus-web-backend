using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.TransactionFeature.ApproveTransaction;

public sealed class ApproveTransactionEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/transactions/{id:guid}/approve", async (
            Guid id,
            ApproveTransactionRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<ApproveTransactionRequest, ApproveTransactionResponse>();
            var result = await handler.HandleAsync(request with { Id = id }, ct);
            return Results.Ok(result);
        })
        .WithTags("Transactions")
        .WithName("ApproveTransaction")
        .RequireAuthorization()
        .Produces<ApproveTransactionResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
