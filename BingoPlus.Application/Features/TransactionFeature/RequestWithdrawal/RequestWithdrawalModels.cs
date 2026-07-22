namespace BingoPlus.Application.Features.TransactionFeature.RequestWithdrawal;

public sealed record RequestWithdrawalRequest(Guid UserId, decimal Amount, string? Notes);

public sealed record RequestWithdrawalResponse(
    Guid Id,
    Guid UserId,
    string Type,
    decimal Amount,
    string Status,
    string? Notes,
    DateTime CreatedOn);
