using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.UserFeature.GetUserById;

public sealed class GetUserByIdEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/users/{id:guid}", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetUserByIdRequest, Result<UserResponse>>();
            var result = await handler.HandleAsync(new GetUserByIdRequest(id), ct);
            return result.Match(
                user => Results.Ok(user),
                error => Results.NotFound(new { error.Code, error.Description }));
        })
        .WithTags("Users")
        .WithName("GetUserById")
        .RequireAuthorization()
        .Produces<UserResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
