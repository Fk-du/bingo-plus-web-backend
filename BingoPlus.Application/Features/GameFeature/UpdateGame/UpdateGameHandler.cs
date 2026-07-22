using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.UpdateGame;

public sealed class UpdateGameHandler(
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<UpdateGameRequest, UpdateGameResponse>
{
    public async Task<UpdateGameResponse> HandleAsync(UpdateGameRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.Id, cancellationToken);

        if (game is null)
        {
            throw new ArgumentException("Game not found");
        }

        if (game.Status != GameStatus.WAITING)
        {
            throw new InvalidOperationException("Can only update games in WAITING status");
        }

        game.RoomId = request.RoomId;
        game.AgentId = request.AgentId;
        game.BetAmount = request.BetAmount;

        await gameRepository.UpdateAsync(game, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new UpdateGameResponse(
            game.Id,
            game.RoomId,
            game.AgentId,
            game.Status,
            game.BetAmount,
            game.StartedAt,
            game.EndedAt);
    }
}
