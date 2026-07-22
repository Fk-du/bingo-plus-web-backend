using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.CreateGame;

public sealed class CreateGameHandler(
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<CreateGameRequest, CreateGameResponse>
{
    public async Task<CreateGameResponse> HandleAsync(CreateGameRequest request, CancellationToken cancellationToken)
    {
        var game = new Game
        {
            Id = Guid.NewGuid(),
            RoomId = request.RoomId,
            AgentId = request.AgentId,
            Status = GameStatus.WAITING,
            BetAmount = request.BetAmount,
            CreatedOn = DateTime.UtcNow,
        };

        await gameRepository.AddAsync(game, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new CreateGameResponse(
            game.Id,
            game.RoomId,
            game.AgentId,
            game.Status,
            game.BetAmount,
            game.StartedAt,
            game.EndedAt);
    }
}
