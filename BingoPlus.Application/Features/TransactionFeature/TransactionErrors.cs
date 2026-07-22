using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.TransactionFeature;

public static class TransactionErrors
{
    public static Error UserNotFound =>
        Error.NotFound("Transaction.UserNotFound", "User not found");

    public static Error TransactionNotFound =>
        Error.NotFound("Transaction.TransactionNotFound", "Transaction not found");

    public static Error InsufficientBalance =>
        Error.Failure("Transaction.InsufficientBalance", "Insufficient balance");

    public static Error InvalidAmount =>
        Error.Validation("Transaction.InvalidAmount", "Amount must be greater than zero");

    public static Error TransactionNotPending =>
        Error.Conflict("Transaction.TransactionNotPending", "Transaction is not in pending status");

    public static Error InvalidTransactionType =>
        Error.Validation("Transaction.InvalidTransactionType", "Invalid transaction type for this operation");
}
