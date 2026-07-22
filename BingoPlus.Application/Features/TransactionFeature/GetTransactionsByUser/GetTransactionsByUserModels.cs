namespace BingoPlus.Application.Features.TransactionFeature.GetTransactionsByUser;

public sealed record GetTransactionsByUserRequest(Guid UserId);

public sealed record GetTransactionsByUserResponse(List<TransactionResponse> Transactions);

public sealed record TransactionResponse(
    Guid Id,
    Guid UserId,
    string Type,
    decimal Amount,
    string Status,
    string? ProofUrl,
    string? Notes,
    DateTime CreatedOn,
    DateTime? UpdatedOn);
