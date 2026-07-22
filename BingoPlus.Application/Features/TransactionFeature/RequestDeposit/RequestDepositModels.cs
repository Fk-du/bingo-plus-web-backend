namespace BingoPlus.Application.Features.TransactionFeature.RequestDeposit;

public sealed record RequestDepositRequest(Guid UserId, decimal Amount, string? ProofUrl, string? Notes);

public sealed record RequestDepositResponse(
    Guid Id,
    Guid UserId,
    string Type,
    decimal Amount,
    string Status,
    string? ProofUrl,
    string? Notes,
    DateTime CreatedOn);
