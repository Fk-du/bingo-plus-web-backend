using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.TransactionFeature.RequestDeposit;

public sealed class RequestDepositEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/transactions/deposit", async (
            RequestDepositRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<RequestDepositRequest, RequestDepositResponse>();
            var result = await handler.HandleAsync(request, ct);
            return Results.Ok(result);
        })
        .WithTags("Transactions")
        .WithName("RequestDeposit")
        .RequireAuthorization()
        .Produces<RequestDepositResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
