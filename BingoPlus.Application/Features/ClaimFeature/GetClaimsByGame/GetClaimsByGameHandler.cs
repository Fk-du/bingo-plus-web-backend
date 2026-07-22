using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.ClaimFeature.GetClaimsByGame;

public sealed class GetClaimsByGameHandler(
    IRepository<Claim> claimRepository,
    IRepository<Game> gameRepository) : IHandler<GetClaimsByGameRequest, GetClaimsByGameResponse>
{
    public async Task<GetClaimsByGameResponse> HandleAsync(GetClaimsByGameRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken);
        if (game is null)
        {
            throw new ArgumentException(ClaimErrors.GameNotFound.Description);
        }

        var allClaims = await claimRepository.GetAllAsync(cancellationToken);
        var gameClaims = allClaims
            .Where(c => c.GameId == request.GameId)
            .OrderByDescending(c => c.CreatedOn)
            .Select(c => new ClaimResponse(
                c.Id,
                c.GameId,
                c.PlayerId,
                c.Pattern,
                c.Status.ToString(),
                c.CalledNumbersSnapshot,
                c.CreatedOn))
            .ToList();

        return new GetClaimsByGameResponse(request.GameId, gameClaims);
    }
}
