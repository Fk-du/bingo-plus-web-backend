using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.GameFeature.CallNumber;

public sealed class CallNumberEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/games/{id:guid}/call-number", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<CallNumberRequest, CallNumberResponse>();
            var result = await handler.HandleAsync(new CallNumberRequest(id), ct);
            return Results.Ok(result);
        })
        .WithTags("Games")
        .WithName("CallNumber")
        .RequireAuthorization()
        .Produces<CallNumberResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
