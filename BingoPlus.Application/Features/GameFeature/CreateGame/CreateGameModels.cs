using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.CreateGame;

public sealed record CreateGameRequest(
    Guid RoomId,
    Guid? AgentId,
    decimal BetAmount);

public sealed record CreateGameResponse(
    Guid Id,
    Guid RoomId,
    Guid? AgentId,
    GameStatus Status,
    decimal BetAmount,
    DateTime? StartedAt,
    DateTime? EndedAt);
