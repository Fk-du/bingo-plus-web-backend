using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.RoomFeature.GetRoomById;

public sealed class GetRoomByIdEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/rooms/{id:guid}", async (
            Guid id,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetRoomByIdRequest, Domain.Abstractions.Result<RoomResponse>>();
            var result = await handler.HandleAsync(new GetRoomByIdRequest(id), ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { result.Error.Code, result.Error.Description });
        })
        .WithTags("Rooms")
        .WithName("GetRoomById")
        .Produces<RoomResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
