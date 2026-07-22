using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Entities;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace BingoPlus.Application.Features.AuthFeature.Me;

public sealed class MeEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/auth/me", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                ?? httpContext.User.FindFirst("sub");

            if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Results.Unauthorized();
            }

            var handler = httpContext.ResolveHandler<MeRequest, Login.UserResponse>();
            var result = await handler.HandleAsync(new MeRequest(userId), ct);
            return Results.Ok(result);
        })
        .WithTags("Auth")
        .WithName("GetMe")
        .RequireAuthorization()
        .Produces<Login.UserResponse>()
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
