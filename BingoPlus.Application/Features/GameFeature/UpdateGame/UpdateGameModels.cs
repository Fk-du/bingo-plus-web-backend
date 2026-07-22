using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.UpdateGame;

public sealed record UpdateGameRequest(
    Guid Id,
    Guid RoomId,
    Guid? AgentId,
    decimal BetAmount);

public sealed record UpdateGameResponse(
    Guid Id,
    Guid RoomId,
    Guid? AgentId,
    GameStatus Status,
    decimal BetAmount,
    DateTime? StartedAt,
    DateTime? EndedAt);
