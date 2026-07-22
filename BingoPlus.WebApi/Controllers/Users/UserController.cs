using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.UserFeature.GetAllUsers;
using BingoPlus.Application.Features.UserFeature.GetUserBalance;
using BingoPlus.Application.Features.UserFeature.GetUserById;
using BingoPlus.Application.Features.UserFeature.UpdateUser;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using UserByIdResponse = BingoPlus.Application.Features.UserFeature.GetUserById.UserResponse;

namespace BingoPlus.WebApi.Controllers.Users;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController(
    IHandler<GetAllUsersRequest, Result<IEnumerable<UserByIdResponse>>> getAllUsersHandler,
    IHandler<GetUserByIdRequest, Result<UserByIdResponse>> getUserByIdHandler,
    IHandler<GetUserBalanceRequest, Result<UserBalanceResponse>> getUserBalanceHandler,
    IHandler<UpdateUserRequest, Result<UserByIdResponse>> updateUserHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserByIdResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getAllUsersHandler.HandleAsync(new GetAllUsersRequest(), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return BadRequest(ToProblemDetails(result.Error));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getUserByIdHandler.HandleAsync(new GetUserByIdRequest(id), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return NotFound(ToProblemDetails(result.Error));
    }

    [HttpGet("{id:guid}/balance")]
    [ProducesResponseType(typeof(UserBalanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBalance(Guid id, CancellationToken ct)
    {
        var result = await getUserBalanceHandler.HandleAsync(new GetUserBalanceRequest(id), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return NotFound(ToProblemDetails(result.Error));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UserByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken ct)
    {
        var result = await updateUserHandler.HandleAsync(request with { Id = id }, ct);
        if (result.IsSuccess) return Ok(result.Value);
        return NotFound(ToProblemDetails(result.Error));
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
