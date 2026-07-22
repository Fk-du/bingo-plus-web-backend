using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.GetAllGames;

public sealed class GetAllGamesHandler(
    IRepository<Game> gameRepository) : IHandler<GetAllGamesRequest, List<GetAllGamesResponse>>
{
    public async Task<List<GetAllGamesResponse>> HandleAsync(GetAllGamesRequest request, CancellationToken cancellationToken)
    {
        var games = await gameRepository.GetAllAsync(cancellationToken);

        return games.Select(g => new GetAllGamesResponse(
            g.Id,
            g.RoomId,
            g.AgentId,
            g.Status,
            g.BetAmount,
            g.StartedAt,
            g.EndedAt)).ToList();
    }
}
