using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;

namespace BingoPlus.Application.Features.RoomFeature.GetAllRooms;

public sealed class GetAllRoomsHandler(
    IRepository<Room> roomRepository) : IHandler<GetAllRoomsRequest, Result<IReadOnlyList<RoomResponse>>>
{
    public async Task<Result<IReadOnlyList<RoomResponse>>> HandleAsync(GetAllRoomsRequest request, CancellationToken cancellationToken)
    {
        var rooms = await roomRepository.GetAllAsync(cancellationToken);
        var response = rooms.Select(r => r.ToResponse()).ToList();

        return Result.Success<IReadOnlyList<RoomResponse>>(response);
    }
}

public sealed record GetAllRoomsRequest();
