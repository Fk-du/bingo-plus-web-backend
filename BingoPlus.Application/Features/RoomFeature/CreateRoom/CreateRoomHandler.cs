using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.RoomFeature.CreateRoom;

public sealed class CreateRoomHandler(
    IRepository<Room> roomRepository,
    IUnitOfWork unitOfWork) : IHandler<CreateRoomRequest, Result<RoomResponse>>
{
    public async Task<Result<RoomResponse>> HandleAsync(CreateRoomRequest request, CancellationToken cancellationToken)
    {
        var room = new Room
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            MinPlayers = request.MinPlayers,
            MaxPlayers = request.MaxPlayers,
            EntryFee = request.EntryFee,
            IsActive = true,
            CreatedBy = request.CreatedBy,
            CreatedOn = DateTime.UtcNow,
        };

        await roomRepository.AddAsync(room, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success(room.ToResponse());
    }
}

public sealed record CreateRoomRequest(
    string Name,
    string? Description,
    int MinPlayers,
    int MaxPlayers,
    decimal EntryFee,
    Guid CreatedBy);

public sealed record RoomResponse(
    Guid Id,
    string Name,
    string? Description,
    int MinPlayers,
    int MaxPlayers,
    decimal EntryFee,
    bool IsActive,
    Guid CreatedBy,
    DateTime CreatedOn);

internal static class RoomMappings
{
    public static RoomResponse ToResponse(this Room room) =>
        new(
            room.Id,
            room.Name,
            room.Description,
            room.MinPlayers,
            room.MaxPlayers,
            room.EntryFee,
            room.IsActive,
            room.CreatedBy,
            room.CreatedOn);
}
