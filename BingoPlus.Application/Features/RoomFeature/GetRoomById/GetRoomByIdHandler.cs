using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;

namespace BingoPlus.Application.Features.RoomFeature.GetRoomById;

public sealed class GetRoomByIdHandler(
    IRepository<Room> roomRepository) : IHandler<GetRoomByIdRequest, Result<RoomResponse>>
{
    public async Task<Result<RoomResponse>> HandleAsync(GetRoomByIdRequest request, CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetByIdAsync(request.Id, cancellationToken);

        if (room is null)
        {
            return Result.Failure<RoomResponse>(RoomErrors.NotFound);
        }

        return Result.Success(room.ToResponse());
    }
}

public sealed record GetRoomByIdRequest(Guid Id);
