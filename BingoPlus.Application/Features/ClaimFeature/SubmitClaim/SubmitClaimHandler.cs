using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.ClaimFeature.SubmitClaim;

public sealed class SubmitClaimHandler(
    IRepository<Claim> claimRepository,
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<SubmitClaimRequest, SubmitClaimResponse>
{
    public async Task<SubmitClaimResponse> HandleAsync(SubmitClaimRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken);
        if (game is null)
        {
            throw new ArgumentException(ClaimErrors.GameNotFound.Description);
        }

        if (string.IsNullOrWhiteSpace(request.Pattern))
        {
            throw new ArgumentException(ClaimErrors.InvalidPattern.Description);
        }

        var claim = new Claim
        {
            Id = Guid.NewGuid(),
            GameId = request.GameId,
            PlayerId = request.PlayerId,
            Pattern = request.Pattern,
            Status = ClaimStatus.PENDING,
            CalledNumbersSnapshot = request.CalledNumbersSnapshot,
            CreatedOn = DateTime.UtcNow,
        };

        await claimRepository.AddAsync(claim, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(claim);
    }

    private static SubmitClaimResponse MapToResponse(Claim c) =>
        new(c.Id, c.GameId, c.PlayerId, c.Pattern, c.Status.ToString(), c.CalledNumbersSnapshot);
}
