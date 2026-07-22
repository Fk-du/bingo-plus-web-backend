using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.PromotionFeature.GetAllPromotions;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.PromotionFeature.UpdatePromotion;

public sealed class UpdatePromotionEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPut("/api/promotions/{id:guid}", async (
            Guid id,
            UpdatePromotionRequest body,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<UpdatePromotionRequest, Result<PromotionResponse>>();
            var request = body with { Id = id };
            var result = await handler.HandleAsync(request, ct);
            return result.Match(
                promotion => Results.Ok(promotion),
                error => Results.NotFound(new { error.Code, error.Description }));
        })
        .WithTags("Promotions")
        .WithName("UpdatePromotion")
        .RequireAuthorization()
        .Produces<PromotionResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
