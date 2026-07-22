namespace BingoPlus.Application.Features.TransactionFeature.RejectTransaction;

public sealed record RejectTransactionRequest(Guid Id, string? Notes);

public sealed record RejectTransactionResponse(
    Guid Id,
    Guid UserId,
    string Type,
    decimal Amount,
    string Status,
    string? Notes,
    DateTime UpdatedOn);
