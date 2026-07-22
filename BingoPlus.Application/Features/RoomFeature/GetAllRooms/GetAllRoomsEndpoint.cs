using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.RoomFeature.GetAllRooms;

public sealed class GetAllRoomsEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/rooms", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetAllRoomsRequest, Domain.Abstractions.Result<IReadOnlyList<RoomResponse>>>();
            var result = await handler.HandleAsync(new GetAllRoomsRequest(), ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { result.Error.Code, result.Error.Description });
        })
        .WithTags("Rooms")
        .WithName("GetAllRooms")
        .Produces<IReadOnlyList<RoomResponse>>()
        .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}
