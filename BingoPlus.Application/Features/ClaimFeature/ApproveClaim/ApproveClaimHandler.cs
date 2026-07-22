using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.ClaimFeature.ApproveClaim;

public sealed class ApproveClaimHandler(
    IRepository<Claim> claimRepository,
    IUnitOfWork unitOfWork) : IHandler<ApproveClaimRequest, ApproveClaimResponse>
{
    public async Task<ApproveClaimResponse> HandleAsync(ApproveClaimRequest request, CancellationToken cancellationToken)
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

        claim.Status = ClaimStatus.APPROVED;
        claim.UpdatedOn = DateTime.UtcNow;

        await claimRepository.UpdateAsync(claim, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return MapToResponse(claim);
    }

    private static ApproveClaimResponse MapToResponse(Claim c) =>
        new(c.Id, c.GameId, c.PlayerId, c.Pattern, c.Status.ToString(), c.UpdatedOn ?? c.CreatedOn);
}
