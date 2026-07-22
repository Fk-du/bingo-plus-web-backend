using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.RoomFeature.UpdateRoom;

public sealed class UpdateRoomEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/rooms/{id:guid}", async (
            Guid id,
            UpdateRoomRequest request,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<UpdateRoomRequest, Domain.Abstractions.Result<RoomResponse>>();
            var result = await handler.HandleAsync(request with { Id = id }, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : MapError(result.Error);
        })
        .WithTags("Rooms")
        .WithName("UpdateRoom")
        .RequireAuthorization()
        .Produces<RoomResponse>()
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);

        static IResult MapError(Error error) => error.Type switch
        {
            ErrorType.NotFound => Results.NotFound(new { error.Code, error.Description }),
            ErrorType.Conflict => Results.Conflict(new { error.Code, error.Description }),
            ErrorType.Validation => Results.BadRequest(new { error.Code, error.Description }),
            _ => Results.BadRequest(new { error.Code, error.Description })
        };
    }
}
