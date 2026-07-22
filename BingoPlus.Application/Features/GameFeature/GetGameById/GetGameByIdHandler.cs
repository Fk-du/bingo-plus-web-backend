using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.GetGameById;

public sealed class GetGameByIdHandler(
    IRepository<Game> gameRepository) : IHandler<GetGameByIdRequest, GetGameByIdResponse>
{
    public async Task<GetGameByIdResponse> HandleAsync(GetGameByIdRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.Id, cancellationToken);

        if (game is null)
        {
            throw new ArgumentException("Game not found");
        }

        return new GetGameByIdResponse(
            game.Id,
            game.RoomId,
            game.AgentId,
            game.Status,
            game.BetAmount,
            game.CalledNumbers?.RootElement.GetRawText(),
            game.WinningPattern,
            game.WinnerId,
            game.StartedAt,
            game.EndedAt);
    }
}
