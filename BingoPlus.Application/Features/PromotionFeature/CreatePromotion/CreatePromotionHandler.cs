using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.PromotionFeature.CreatePromotion;

public sealed class CreatePromotionHandler(
    IRepository<Promotion> promotionRepository,
    IUnitOfWork unitOfWork) : IHandler<CreatePromotionRequest, Result<PromotionResponse>>
{
    public async Task<Result<PromotionResponse>> HandleAsync(CreatePromotionRequest request, CancellationToken cancellationToken)
    {
        var promotion = new Promotion
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            BonusAmount = request.BonusAmount,
            MinDeposit = request.MinDeposit,
            ExpiresAt = request.ExpiresAt,
            IsActive = true,
            CreatedBy = request.CreatedBy,
            CreatedOn = DateTime.UtcNow,
        };

        await promotionRepository.AddAsync(promotion, cancellationToken);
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

public sealed record CreatePromotionRequest(
    Guid CreatedBy,
    string Title,
    string? Description,
    decimal BonusAmount,
    decimal MinDeposit,
    DateTime? ExpiresAt);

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
