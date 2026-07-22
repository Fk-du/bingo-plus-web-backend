using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.CallNumber;

public sealed record CallNumberRequest(Guid Id);

public sealed record CallNumberResponse(
    Guid Id,
    GameStatus Status,
    int CalledNumber,
    string CalledNumbers);
