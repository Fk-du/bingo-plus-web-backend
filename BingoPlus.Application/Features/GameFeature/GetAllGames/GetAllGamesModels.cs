using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.GetAllGames;

public sealed record GetAllGamesRequest();

public sealed record GetAllGamesResponse(
    Guid Id,
    Guid RoomId,
    Guid? AgentId,
    GameStatus Status,
    decimal BetAmount,
    DateTime? StartedAt,
    DateTime? EndedAt);
