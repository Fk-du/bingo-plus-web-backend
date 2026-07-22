using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace BingoPlus.Application.Features.RoomFeature.CreateRoom;

public sealed class CreateRoomEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/rooms", async (
            CreateRoomRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                ?? httpContext.User.FindFirst("sub");

            if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return Results.Unauthorized();
            }

            var handler = httpContext.ResolveHandler<CreateRoomRequest, Domain.Abstractions.Result<RoomResponse>>();
            var result = await handler.HandleAsync(request with { CreatedBy = userId }, ct);
            return result.IsSuccess
                ? Results.Created($"/api/rooms/{result.Value.Id}", result.Value)
                : MapError(result.Error);
        })
        .WithTags("Rooms")
        .WithName("CreateRoom")
        .RequireAuthorization()
        .Produces<RoomResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);

        static IResult MapError(Error error) => error.Type switch
        {
            ErrorType.Conflict => Results.Conflict(new { error.Code, error.Description }),
            ErrorType.Validation => Results.BadRequest(new { error.Code, error.Description }),
            _ => Results.BadRequest(new { error.Code, error.Description })
        };
    }
}
