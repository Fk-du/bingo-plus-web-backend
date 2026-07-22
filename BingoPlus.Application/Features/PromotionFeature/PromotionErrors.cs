using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.PromotionFeature;

public static class PromotionErrors
{
    public static Error PromotionNotFound =>
        Error.NotFound("Promotion.NotFound", "Promotion not found");
}
