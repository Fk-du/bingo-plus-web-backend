using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.ClaimFeature.ApproveClaim;
using BingoPlus.Application.Features.ClaimFeature.GetClaimsByGame;
using BingoPlus.Application.Features.ClaimFeature.RejectClaim;
using BingoPlus.Application.Features.ClaimFeature.SubmitClaim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Claims;

[ApiController]
[Route("api")]
[Authorize]
public class ClaimController(
    IHandler<GetClaimsByGameRequest, GetClaimsByGameResponse> getClaimsByGameHandler,
    IHandler<SubmitClaimRequest, SubmitClaimResponse> submitClaimHandler,
    IHandler<ApproveClaimRequest, ApproveClaimResponse> approveClaimHandler,
    IHandler<RejectClaimRequest, RejectClaimResponse> rejectClaimHandler) : ControllerBase
{
    [HttpGet("games/{gameId:guid}/claims")]
    [ProducesResponseType(typeof(GetClaimsByGameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByGame(Guid gameId, CancellationToken ct)
    {
        var result = await getClaimsByGameHandler.HandleAsync(
            new GetClaimsByGameRequest(gameId), ct);
        return Ok(result);
    }

    [HttpPost("games/{gameId:guid}/claims")]
    [ProducesResponseType(typeof(SubmitClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Submit(
        Guid gameId,
        [FromBody] SubmitClaimRequest request,
        CancellationToken ct)
    {
        var result = await submitClaimHandler.HandleAsync(
            request with { GameId = gameId }, ct);
        return Ok(result);
    }

    [HttpPut("claims/{id:guid}/approve")]
    [ProducesResponseType(typeof(ApproveClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody] ApproveClaimRequest request,
        CancellationToken ct)
    {
        var result = await approveClaimHandler.HandleAsync(
            request with { Id = id }, ct);
        return Ok(result);
    }

    [HttpPut("claims/{id:guid}/reject")]
    [ProducesResponseType(typeof(RejectClaimResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody] RejectClaimRequest request,
        CancellationToken ct)
    {
        var result = await rejectClaimHandler.HandleAsync(
            request with { Id = id }, ct);
        return Ok(result);
    }
}
