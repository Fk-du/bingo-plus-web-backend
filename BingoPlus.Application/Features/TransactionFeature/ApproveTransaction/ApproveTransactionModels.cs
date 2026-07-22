namespace BingoPlus.Application.Features.TransactionFeature.ApproveTransaction;

public sealed record ApproveTransactionRequest(Guid Id, string? Notes);

public sealed record ApproveTransactionResponse(
    Guid Id,
    Guid UserId,
    string Type,
    decimal Amount,
    string Status,
    string? Notes,
    DateTime UpdatedOn);
