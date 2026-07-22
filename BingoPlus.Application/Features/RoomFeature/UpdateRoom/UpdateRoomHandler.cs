using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;

namespace BingoPlus.Application.Features.RoomFeature.UpdateRoom;

public sealed class UpdateRoomHandler(
    IRepository<Room> roomRepository,
    IUnitOfWork unitOfWork) : IHandler<UpdateRoomRequest, Result<RoomResponse>>
{
    public async Task<Result<RoomResponse>> HandleAsync(UpdateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetByIdAsync(request.Id, cancellationToken);

        if (room is null)
        {
            return Result.Failure<RoomResponse>(RoomErrors.NotFound);
        }

        room.Name = request.Name;
        room.Description = request.Description;
        room.MinPlayers = request.MinPlayers;
        room.MaxPlayers = request.MaxPlayers;
        room.EntryFee = request.EntryFee;
        room.IsActive = request.IsActive;
        room.UpdatedOn = DateTime.UtcNow;

        await roomRepository.UpdateAsync(room, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success(room.ToResponse());
    }
}

public sealed record UpdateRoomRequest(
    Guid Id,
    string Name,
    string? Description,
    int MinPlayers,
    int MaxPlayers,
    decimal EntryFee,
    bool IsActive);
