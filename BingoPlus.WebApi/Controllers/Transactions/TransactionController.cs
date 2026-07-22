using System.Security.Claims;
using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.TransactionFeature.ApproveTransaction;
using BingoPlus.Application.Features.TransactionFeature.GetTransactionsByUser;
using BingoPlus.Application.Features.TransactionFeature.RejectTransaction;
using BingoPlus.Application.Features.TransactionFeature.RequestDeposit;
using BingoPlus.Application.Features.TransactionFeature.RequestWithdrawal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Transactions;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionController(
    IHandler<GetTransactionsByUserRequest, GetTransactionsByUserResponse> getTransactionsHandler,
    IHandler<RequestDepositRequest, RequestDepositResponse> requestDepositHandler,
    IHandler<RequestWithdrawalRequest, RequestWithdrawalResponse> requestWithdrawalHandler,
    IHandler<ApproveTransactionRequest, ApproveTransactionResponse> approveTransactionHandler,
    IHandler<RejectTransactionRequest, RejectTransactionResponse> rejectTransactionHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(GetTransactionsByUserResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByUser(CancellationToken ct)
    {
        var result = await getTransactionsHandler.HandleAsync(
            new GetTransactionsByUserRequest(Guid.Empty), ct);
        return Ok(result);
    }

    [HttpPost("deposit")]
    [ProducesResponseType(typeof(RequestDepositResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestDeposit(
        [FromBody] RequestDepositRequest request,
        CancellationToken ct)
    {
        var result = await requestDepositHandler.HandleAsync(request, ct);
        return Ok(result);
    }

    [HttpPost("withdraw")]
    [ProducesResponseType(typeof(RequestWithdrawalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RequestWithdrawal(
        [FromBody] RequestWithdrawalRequest request,
        CancellationToken ct)
    {
        var result = await requestWithdrawalHandler.HandleAsync(request, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}/approve")]
    [ProducesResponseType(typeof(ApproveTransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody] ApproveTransactionRequest request,
        CancellationToken ct)
    {
        var result = await approveTransactionHandler.HandleAsync(
            request with { Id = id }, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}/reject")]
    [ProducesResponseType(typeof(RejectTransactionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody] RejectTransactionRequest request,
        CancellationToken ct)
    {
        var result = await rejectTransactionHandler.HandleAsync(
            request with { Id = id }, ct);
        return Ok(result);
    }
}
