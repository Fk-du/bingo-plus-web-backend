using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Domain.Abstractions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.PromotionFeature.GetAllPromotions;

public sealed class GetAllPromotionsEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapGet("/api/promotions", async (
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var handler = httpContext.ResolveHandler<GetAllPromotionsRequest, Result<IEnumerable<PromotionResponse>>>();
            var result = await handler.HandleAsync(new GetAllPromotionsRequest(), ct);
            return result.Match(
                promotions => Results.Ok(promotions),
                error => Results.BadRequest(new { error.Code, error.Description }));
        })
        .WithTags("Promotions")
        .WithName("GetAllPromotions")
        .RequireAuthorization()
        .Produces<IEnumerable<PromotionResponse>>()
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
