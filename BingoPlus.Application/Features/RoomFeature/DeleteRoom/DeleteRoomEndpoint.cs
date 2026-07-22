using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.RoomFeature.DeleteRoom;

public sealed class DeleteRoomEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapDelete("/api/rooms/{id:guid}", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<DeleteRoomRequest, Domain.Abstractions.Result<bool>>();
            var result = await handler.HandleAsync(new DeleteRoomRequest(id), ct);
            return result.IsSuccess
                ? Results.NoContent()
                : Results.NotFound(new { result.Error.Code, result.Error.Description });
        })
        .WithTags("Rooms")
        .WithName("DeleteRoom")
        .RequireAuthorization()
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
