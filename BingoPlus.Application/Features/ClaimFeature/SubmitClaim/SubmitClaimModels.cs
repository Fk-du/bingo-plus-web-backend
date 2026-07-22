using System.Text.Json;

namespace BingoPlus.Application.Features.ClaimFeature.SubmitClaim;

public sealed record SubmitClaimRequest(Guid GameId, Guid PlayerId, string Pattern, JsonDocument? CalledNumbersSnapshot);

public sealed record SubmitClaimResponse(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    string Pattern,
    string Status,
    JsonDocument? CalledNumbersSnapshot);
