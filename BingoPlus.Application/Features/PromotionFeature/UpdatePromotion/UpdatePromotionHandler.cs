using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Application.Features.PromotionFeature.CreatePromotion;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.PromotionFeature.UpdatePromotion;

public sealed class UpdatePromotionHandler(
    IRepository<Promotion> promotionRepository,
    IUnitOfWork unitOfWork) : IHandler<UpdatePromotionRequest, Result<PromotionResponse>>
{
    public async Task<Result<PromotionResponse>> HandleAsync(UpdatePromotionRequest request, CancellationToken cancellationToken)
    {
        var promotion = await promotionRepository.GetByIdAsync(request.Id, cancellationToken);

        if (promotion is null)
            return PromotionErrors.PromotionNotFound;

        if (request.Title is not null)
            promotion.Title = request.Title;

        if (request.Description is not null)
            promotion.Description = request.Description;

        if (request.BonusAmount.HasValue)
            promotion.BonusAmount = request.BonusAmount.Value;

        if (request.MinDeposit.HasValue)
            promotion.MinDeposit = request.MinDeposit.Value;

        if (request.ExpiresAt.HasValue)
            promotion.ExpiresAt = request.ExpiresAt.Value;

        if (request.IsActive.HasValue)
            promotion.IsActive = request.IsActive.Value;

        promotion.UpdatedOn = DateTime.UtcNow;

        await promotionRepository.UpdateAsync(promotion, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new PromotionResponse(
            promotion.Id,
            promotion.Title,
            promotion.Description,
            promotion.BonusAmount,
            promotion.MinDeposit,
            promotion.ExpiresAt,
            promotion.IsActive,
            promotion.CreatedBy,
            promotion.CreatedOn);
    }
}

public sealed record UpdatePromotionRequest(
    Guid Id,
    string? Title,
    string? Description,
    decimal? BonusAmount,
    decimal? MinDeposit,
    DateTime? ExpiresAt,
    bool? IsActive);
