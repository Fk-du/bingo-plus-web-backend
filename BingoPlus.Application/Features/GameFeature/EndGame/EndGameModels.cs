using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.EndGame;

public sealed record EndGameRequest(
    Guid Id,
    Guid? WinnerId,
    string? WinningPattern);

public sealed record EndGameResponse(
    Guid Id,
    GameStatus Status,
    Guid? WinnerId,
    string? WinningPattern,
    DateTime? EndedAt);
