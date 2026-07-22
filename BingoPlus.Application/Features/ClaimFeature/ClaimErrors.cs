using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.ClaimFeature;

public static class ClaimErrors
{
    public static Error GameNotFound =>
        Error.NotFound("Claim.GameNotFound", "Game not found");

    public static Error PlayerNotFound =>
        Error.NotFound("Claim.PlayerNotFound", "Player not found");

    public static Error ClaimNotFound =>
        Error.NotFound("Claim.ClaimNotFound", "Claim not found");

    public static Error ClaimNotPending =>
        Error.Conflict("Claim.ClaimNotPending", "Claim is not in pending status");

    public static Error InvalidPattern =>
        Error.Validation("Claim.InvalidPattern", "Winning pattern is required");

    public static Error ClaimNotAllowed =>
        Error.Failure("Claim.ClaimNotAllowed", "Cannot submit claim for this game");
}
