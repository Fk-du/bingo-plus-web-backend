using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.StartGame;

public sealed record StartGameRequest(Guid Id);

public sealed record StartGameResponse(
    Guid Id,
    GameStatus Status,
    DateTime? StartedAt);
