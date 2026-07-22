using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.GameCardFeature.GetCardsByGame;
using BingoPlus.Application.Features.GameCardFeature.MarkNumber;
using BingoPlus.Application.Features.GameCardFeature.PurchaseCards;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Games;

[ApiController]
[Route("api/games/{gameId:guid}/cards")]
[Authorize]
public class GameCardController(
    IHandler<GetCardsByGameRequest, GetCardsByGameResponse> getCardsHandler,
    IHandler<PurchaseCardsRequest, PurchaseCardsResponse> purchaseCardsHandler,
    IHandler<MarkNumberRequest, MarkNumberResponse> markNumberHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(GetCardsByGameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCardsByGame(
        Guid gameId,
        CancellationToken ct)
    {
        var result = await getCardsHandler.HandleAsync(
            new GetCardsByGameRequest(gameId, Guid.Empty), ct);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PurchaseCardsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PurchaseCards(
        Guid gameId,
        [FromBody] PurchaseCardsRequest request,
        CancellationToken ct)
    {
        var result = await purchaseCardsHandler.HandleAsync(
            request with { GameId = gameId }, ct);
        return Ok(result);
    }

    [HttpPut("{cardId:guid}/mark")]
    [ProducesResponseType(typeof(MarkNumberResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkNumber(
        Guid gameId,
        Guid cardId,
        [FromBody] MarkNumberRequest request,
        CancellationToken ct)
    {
        var result = await markNumberHandler.HandleAsync(
            request with { GameId = gameId, CardId = cardId }, ct);
        return Ok(result);
    }
}
