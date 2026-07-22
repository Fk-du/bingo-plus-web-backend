using System.Text.Json;

namespace BingoPlus.Application.Features.ClaimFeature.GetClaimsByGame;

public sealed record GetClaimsByGameRequest(Guid GameId);

public sealed record GetClaimsByGameResponse(Guid GameId, List<ClaimResponse> Claims);

public sealed record ClaimResponse(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    string Pattern,
    string Status,
    JsonDocument? CalledNumbersSnapshot,
    DateTime CreatedOn);
