using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.UserFeature.GetUserBalance;

public sealed class GetUserBalanceEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/users/{id:guid}/balance", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetUserBalanceRequest, Result<UserBalanceResponse>>();
            var result = await handler.HandleAsync(new GetUserBalanceRequest(id), ct);
            return result.Match(
                balance => Results.Ok(balance),
                error => Results.NotFound(new { error.Code, error.Description }));
        })
        .WithTags("Users")
        .WithName("GetUserBalance")
        .RequireAuthorization()
        .Produces<UserBalanceResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
