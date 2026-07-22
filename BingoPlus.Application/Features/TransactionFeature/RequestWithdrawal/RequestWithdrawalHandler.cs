using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.TransactionFeature.RequestWithdrawal;

public sealed class RequestWithdrawalHandler(
    IRepository<Transaction> transactionRepository,
    IUnitOfWork unitOfWork) : IHandler<RequestWithdrawalRequest, RequestWithdrawalResponse>
{
    public async Task<RequestWithdrawalResponse> HandleAsync(RequestWithdrawalRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentException(TransactionErrors.InvalidAmount.Description);
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Type = TransactionType.WITHDRAWAL,
            Amount = request.Amount,
            Status = TransactionStatus.PENDING,
            Notes = request.Notes,
            CreatedOn = DateTime.UtcNow,
        };

        await transactionRepository.AddAsync(transaction, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(transaction);
    }

    private static RequestWithdrawalResponse MapToResponse(Transaction t) =>
        new(t.Id, t.UserId, t.Type.ToString(), t.Amount, t.Status.ToString(), t.Notes, t.CreatedOn);
}
