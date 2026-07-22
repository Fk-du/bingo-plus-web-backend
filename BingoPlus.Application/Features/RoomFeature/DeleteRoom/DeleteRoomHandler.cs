using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.RoomFeature.DeleteRoom;

public sealed class DeleteRoomHandler(
    IRepository<Room> roomRepository,
    IUnitOfWork unitOfWork) : IHandler<DeleteRoomRequest, Result<bool>>
{
    public async Task<Result<bool>> HandleAsync(DeleteRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await roomRepository.GetByIdAsync(request.Id, cancellationToken);

        if (room is null)
        {
            return Result.Failure<bool>(RoomErrors.NotFound);
        }

        await roomRepository.DeleteAsync(room, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result.Success(true);
    }
}

public sealed record DeleteRoomRequest(Guid Id);
