using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.TransactionFeature.GetTransactionsByUser;

public sealed class GetTransactionsByUserHandler(
    IRepository<Transaction> transactionRepository) : IHandler<GetTransactionsByUserRequest, GetTransactionsByUserResponse>
{
    public async Task<GetTransactionsByUserResponse> HandleAsync(GetTransactionsByUserRequest request, CancellationToken cancellationToken)
    {
        var allTransactions = await transactionRepository.GetAllAsync(cancellationToken);
        var userTransactions = allTransactions
            .Where(t => t.UserId == request.UserId)
            .OrderByDescending(t => t.CreatedOn)
            .Select(MapToResponse)
            .ToList();

        return new GetTransactionsByUserResponse(userTransactions);
    }

    private static TransactionResponse MapToResponse(Transaction t) =>
        new(t.Id, t.UserId, t.Type.ToString(), t.Amount, t.Status.ToString(), t.ProofUrl, t.Notes, t.CreatedOn, t.UpdatedOn);
}
