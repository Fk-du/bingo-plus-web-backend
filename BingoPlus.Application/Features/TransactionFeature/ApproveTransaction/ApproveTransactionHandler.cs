using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.TransactionFeature.ApproveTransaction;

public sealed class ApproveTransactionHandler(
    IRepository<Transaction> transactionRepository,
    IUnitOfWork unitOfWork) : IHandler<ApproveTransactionRequest, ApproveTransactionResponse>
{
    public async Task<ApproveTransactionResponse> HandleAsync(ApproveTransactionRequest request, CancellationToken cancellationToken)
    {
        var transaction = await transactionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (transaction is null)
        {
            throw new ArgumentException(TransactionErrors.TransactionNotFound.Description);
        }

        if (transaction.Status != TransactionStatus.PENDING)
        {
            throw new ArgumentException(TransactionErrors.TransactionNotPending.Description);
        }

        transaction.Status = TransactionStatus.APPROVED;
        transaction.Notes = request.Notes ?? transaction.Notes;
        transaction.UpdatedOn = DateTime.UtcNow;

        await transactionRepository.UpdateAsync(transaction, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(transaction);
    }

    private static ApproveTransactionResponse MapToResponse(Transaction t) =>
        new(t.Id, t.UserId, t.Type.ToString(), t.Amount, t.Status.ToString(), t.Notes, t.UpdatedOn ?? t.CreatedOn);
}
