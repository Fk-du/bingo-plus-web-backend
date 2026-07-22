using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.AuthFeature.Register;

public sealed class RegisterEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/auth/register", async (
            RegisterRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<RegisterRequest, RegisterResponse>();
            var result = await handler.HandleAsync(request, ct);
            return Results.Ok(result);
        })
        .WithTags("Auth")
        .WithName("Register")
        .Produces<RegisterResponse>()
        .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
