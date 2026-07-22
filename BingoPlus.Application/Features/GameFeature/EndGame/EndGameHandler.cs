using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.EndGame;

public sealed class EndGameHandler(
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<EndGameRequest, EndGameResponse>
{
    public async Task<EndGameResponse> HandleAsync(EndGameRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.Id, cancellationToken);

        if (game is null)
        {
            throw new ArgumentException("Game not found");
        }

        if (game.Status == GameStatus.CANCELLED)
        {
            throw new InvalidOperationException("Game has already ended");
        }

        game.Status = GameStatus.CANCELLED;
        game.EndedAt = DateTime.UtcNow;
        game.WinnerId = request.WinnerId;
        game.WinningPattern = request.WinningPattern;

        await gameRepository.UpdateAsync(game, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new EndGameResponse(
            game.Id,
            game.Status,
            game.WinnerId,
            game.WinningPattern,
            game.EndedAt);
    }
}
