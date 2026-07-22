namespace BingoPlus.Application.Features.ClaimFeature.ApproveClaim;

public sealed record ApproveClaimRequest(Guid Id, string? Notes);

public sealed record ApproveClaimResponse(
    Guid Id,
    Guid GameId,
    Guid PlayerId,
    string Pattern,
    string Status,
    DateTime UpdatedOn);
