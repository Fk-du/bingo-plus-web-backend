using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.StartGame;

public sealed class StartGameHandler(
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<StartGameRequest, StartGameResponse>
{
    public async Task<StartGameResponse> HandleAsync(StartGameRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.Id, cancellationToken);

        if (game is null)
        {
            throw new ArgumentException("Game not found");
        }

        if (game.Status != GameStatus.WAITING)
        {
            throw new InvalidOperationException("Game has already been started");
        }

        game.Status = GameStatus.CALLED;
        game.StartedAt = DateTime.UtcNow;

        await gameRepository.UpdateAsync(game, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new StartGameResponse(
            game.Id,
            game.Status,
            game.StartedAt);
    }
}
