using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.TransactionFeature.RequestDeposit;

public sealed class RequestDepositHandler(
    IRepository<Transaction> transactionRepository,
    IUnitOfWork unitOfWork) : IHandler<RequestDepositRequest, RequestDepositResponse>
{
    public async Task<RequestDepositResponse> HandleAsync(RequestDepositRequest request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
        {
            throw new ArgumentException(TransactionErrors.InvalidAmount.Description);
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Type = TransactionType.DEPOSIT,
            Amount = request.Amount,
            Status = TransactionStatus.PENDING,
            ProofUrl = request.ProofUrl,
            Notes = request.Notes,
            CreatedOn = DateTime.UtcNow,
        };

        await transactionRepository.AddAsync(transaction, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(transaction);
    }

    private static RequestDepositResponse MapToResponse(Transaction t) =>
        new(t.Id, t.UserId, t.Type.ToString(), t.Amount, t.Status.ToString(), t.ProofUrl, t.Notes, t.CreatedOn);
}
