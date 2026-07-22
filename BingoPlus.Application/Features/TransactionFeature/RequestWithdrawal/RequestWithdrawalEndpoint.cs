using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.TransactionFeature.RequestWithdrawal;

public sealed class RequestWithdrawalEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/transactions/withdraw", async (
            RequestWithdrawalRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<RequestWithdrawalRequest, RequestWithdrawalResponse>();
            var result = await handler.HandleAsync(request, ct);
            return Results.Ok(result);
        })
        .WithTags("Transactions")
        .WithName("RequestWithdrawal")
        .RequireAuthorization()
        .Produces<RequestWithdrawalResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
