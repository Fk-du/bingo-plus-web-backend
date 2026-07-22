using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.GetGameById;

public sealed record GetGameByIdRequest(Guid Id);

public sealed record GetGameByIdResponse(
    Guid Id,
    Guid RoomId,
    Guid? AgentId,
    GameStatus Status,
    decimal BetAmount,
    string? CalledNumbers,
    string? WinningPattern,
    Guid? WinnerId,
    DateTime? StartedAt,
    DateTime? EndedAt);
