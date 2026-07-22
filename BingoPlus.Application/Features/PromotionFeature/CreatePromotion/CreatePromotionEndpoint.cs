using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Extensions;
using BingoPlus.Application.Features.PromotionFeature.GetAllPromotions;
using BingoPlus.Domain.Abstractions;
using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace BingoPlus.Application.Features.PromotionFeature.CreatePromotion;

public sealed class CreatePromotionEndpoint : IApiEndpoint
{
    public void MapEndpoint(WebApplication app)
    {
        app.MapPost("/api/promotions", async (
            CreatePromotionRequest body,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)
                ?? httpContext.User.FindFirst("sub");

            if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return Results.Unauthorized();

            var handler = httpContext.ResolveHandler<CreatePromotionRequest, Result<PromotionResponse>>();
            var request = body with { CreatedBy = userId };
            var result = await handler.HandleAsync(request, ct);
            return result.Match(
                promotion => Results.Created($"/api/promotions/{promotion.Id}", promotion),
                error => Results.BadRequest(new { error.Code, error.Description }));
        })
        .WithTags("Promotions")
        .WithName("CreatePromotion")
        .RequireAuthorization()
        .Produces<PromotionResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
