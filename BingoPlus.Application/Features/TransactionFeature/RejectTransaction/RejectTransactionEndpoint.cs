using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.TransactionFeature.RejectTransaction;

public sealed class RejectTransactionEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/transactions/{id:guid}/reject", async (
            Guid id,
            RejectTransactionRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<RejectTransactionRequest, RejectTransactionResponse>();
            var result = await handler.HandleAsync(request with { Id = id }, ct);
            return Results.Ok(result);
        })
        .WithTags("Transactions")
        .WithName("RejectTransaction")
        .RequireAuthorization()
        .Produces<RejectTransactionResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
