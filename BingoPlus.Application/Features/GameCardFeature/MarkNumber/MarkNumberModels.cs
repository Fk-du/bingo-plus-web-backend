using System.Text.Json;

namespace BingoPlus.Application.Features.GameCardFeature.MarkNumber;

public sealed record MarkNumberRequest(Guid GameId, Guid CardId, int Number);

public sealed record MarkNumberResponse(Guid CardId, JsonDocument? MarkedNumbers, bool IsWinner);
