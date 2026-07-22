using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.AuthFeature.Login;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.UserFeature.GetAllUsers;

public sealed class GetAllUsersEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/users", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetAllUsersRequest, Result<IEnumerable<UserResponse>>>();
            var result = await handler.HandleAsync(new GetAllUsersRequest(), ct);
            return result.Match(
                users => Results.Ok(users),
                error => Results.BadRequest(new { error.Code, error.Description }));
        })
        .WithTags("Users")
        .WithName("GetAllUsers")
        .RequireAuthorization()
        .Produces<IEnumerable<UserResponse>>()
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
