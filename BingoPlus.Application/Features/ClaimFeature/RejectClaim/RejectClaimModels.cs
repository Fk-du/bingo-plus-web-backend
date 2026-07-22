namespace BingoPlus.Application.Features.ClaimFeature.RejectClaim;

public sealed record RejectClaimRequest(Guid Id, string? Notes);

public sealed record RejectClaimResponse(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    string Pattern,
    string Status,
    DateTime UpdatedOn);
