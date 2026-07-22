using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.PromotionFeature.GetAllPromotions;

public sealed class GetAllPromotionsHandler(
    IRepository<Promotion> promotionRepository) : IHandler<GetAllPromotionsRequest, Result<IEnumerable<PromotionResponse>>>
{
    public async Task<Result<IEnumerable<PromotionResponse>>> HandleAsync(GetAllPromotionsRequest request, CancellationToken cancellationToken)
    {
        var promotions = await promotionRepository.GetAllAsync(cancellationToken);

        var response = promotions.Select(p => new PromotionResponse(
            p.Id,
            p.Title,
            p.Description,
            p.BonusAmount,
            p.MinDeposit,
            p.ExpiresAt,
            p.IsActive,
            p.CreatedBy,
            p.CreatedOn));

        return Result.Success(response);
    }
}

public sealed record GetAllPromotionsRequest();

public sealed record PromotionResponse(
    Guid Id,
    string Title,
    string? Description,
    decimal BonusAmount,
    decimal MinDeposit,
    DateTime? ExpiresAt,
    bool IsActive,
    Guid CreatedBy,
    DateTime CreatedOn);
