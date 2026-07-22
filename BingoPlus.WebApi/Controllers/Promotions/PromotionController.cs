using System.Security.Claims;
using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.PromotionFeature.CreatePromotion;
using BingoPlus.Application.Features.PromotionFeature.GetAllPromotions;
using BingoPlus.Application.Features.PromotionFeature.UpdatePromotion;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using PromotionResponse = BingoPlus.Application.Features.PromotionFeature.GetAllPromotions.PromotionResponse;
using CreatePromotionResponse = BingoPlus.Application.Features.PromotionFeature.CreatePromotion.PromotionResponse;

namespace BingoPlus.WebApi.Controllers.Promotions;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PromotionController(
    IHandler<GetAllPromotionsRequest, Result<IEnumerable<PromotionResponse>>> getAllPromotionsHandler,
    IHandler<CreatePromotionRequest, Result<CreatePromotionResponse>> createPromotionHandler,
    IHandler<UpdatePromotionRequest, Result<CreatePromotionResponse>> updatePromotionHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PromotionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getAllPromotionsHandler.HandleAsync(new GetAllPromotionsRequest(), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return BadRequest(ToProblemDetails(result.Error));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreatePromotionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePromotionRequest request,
        CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var result = await createPromotionHandler.HandleAsync(
            request with { CreatedBy = userId.Value }, ct);
        if (result.IsSuccess)
            return CreatedAtAction(nameof(GetAll), null, result.Value);
        return BadRequest(ToProblemDetails(result.Error));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CreatePromotionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePromotionRequest request,
        CancellationToken ct)
    {
        var result = await updatePromotionHandler.HandleAsync(request with { Id = id }, ct);
        if (result.IsSuccess) return Ok(result.Value);

        return result.Error.Type switch
        {
            ErrorType.NotFound => NotFound(ToProblemDetails(result.Error)),
            _ => BadRequest(ToProblemDetails(result.Error))
        };
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (claim is not null && Guid.TryParse(claim.Value, out var userId))
            return userId;
        return null;
    }

    private static ProblemDetails ToProblemDetails(Error error) => new()
    {
        Title = error.Description ?? error.Code,
        Status = error.Type switch
        {
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        },
        Detail = error.Description
    };
}
