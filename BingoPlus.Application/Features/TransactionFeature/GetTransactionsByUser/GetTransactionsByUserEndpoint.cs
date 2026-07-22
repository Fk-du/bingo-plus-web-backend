using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.TransactionFeature.GetTransactionsByUser;

public sealed class GetTransactionsByUserEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/transactions", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetTransactionsByUserRequest, GetTransactionsByUserResponse>();
            var result = await handler.HandleAsync(new GetTransactionsByUserRequest(Guid.Empty), ct);
            return Results.Ok(result);
        })
        .WithTags("Transactions")
        .WithName("GetTransactionsByUser")
        .RequireAuthorization()
        .Produces<GetTransactionsByUserResponse>();
    }
}
