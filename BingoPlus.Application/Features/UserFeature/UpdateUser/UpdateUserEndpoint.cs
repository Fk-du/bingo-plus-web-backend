using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.AuthFeature.Login;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.UserFeature.UpdateUser;

public sealed class UpdateUserEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/users/{id:guid}", async (
            Guid id,
            UpdateUserRequest body,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<UpdateUserRequest, Result<UserResponse>>();
            var request = body with { Id = id };
            var result = await handler.HandleAsync(request, ct);
            return result.Match(
                user => Results.Ok(user),
                error => Results.NotFound(new { error.Code, error.Description }));
        })
        .WithTags("Users")
        .WithName("UpdateUser")
        .RequireAuthorization()
        .Produces<UserResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
