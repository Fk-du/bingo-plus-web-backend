using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.ClaimFeature.RejectClaim;

public sealed class RejectClaimHandler(
    IRepository<Claim> claimRepository,
    IUnitOfWork unitOfWork) : IHandler<RejectClaimRequest, RejectClaimResponse>
{
    public async Task<RejectClaimResponse> HandleAsync(RejectClaimRequest request, CancellationToken cancellationToken)
    {
        var claim = await claimRepository.GetByIdAsync(request.Id, cancellationToken);
        if (claim is null)
        {
            throw new ArgumentException(ClaimErrors.ClaimNotFound.Description);
        }

        if (claim.Status != ClaimStatus.PENDING)
        {
            throw new ArgumentException(ClaimErrors.ClaimNotPending.Description);
        }

        claim.Status = ClaimStatus.REJECTED;
        claim.UpdatedOn = DateTime.UtcNow;

        await claimRepository.UpdateAsync(claim, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(claim);
    }

    private static RejectClaimResponse MapToResponse(Claim c) =>
        new(c.Id, c.GameId, c.PlayerId, c.Pattern, c.Status.ToString(), c.UpdatedOn ?? c.CreatedOn);
}
