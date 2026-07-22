using System.Security.Claims;
using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.RoomFeature.CreateRoom;
using BingoPlus.Application.Features.RoomFeature.DeleteRoom;
using BingoPlus.Application.Features.RoomFeature.GetAllRooms;
using BingoPlus.Application.Features.RoomFeature.GetRoomById;
using BingoPlus.Application.Features.RoomFeature.UpdateRoom;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Rooms;

[ApiController]
[Route("api/[controller]")]
public class RoomController(
    IHandler<GetAllRoomsRequest, Result<IReadOnlyList<RoomResponse>>> getAllRoomsHandler,
    IHandler<GetRoomByIdRequest, Result<RoomResponse>> getRoomByIdHandler,
    IHandler<CreateRoomRequest, Result<RoomResponse>> createRoomHandler,
    IHandler<UpdateRoomRequest, Result<RoomResponse>> updateRoomHandler,
    IHandler<DeleteRoomRequest, Result<bool>> deleteRoomHandler) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<RoomResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getAllRoomsHandler.HandleAsync(new GetAllRoomsRequest(), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return BadRequest(ToProblemDetails(result.Error));
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getRoomByIdHandler.HandleAsync(new GetRoomByIdRequest(id), ct);
        if (result.IsSuccess) return Ok(result.Value);
        return NotFound(ToProblemDetails(result.Error));
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] CreateRoomRequest request,
        CancellationToken ct)
    {
        var userId = GetUserId();
        if (userId is null)
            return Unauthorized();

        var result = await createRoomHandler.HandleAsync(
            request with { CreatedBy = userId.Value }, ct);
        if (result.IsSuccess)
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);

        return result.Error.Type switch
        {
            ErrorType.Conflict => Conflict(ToProblemDetails(result.Error)),
            _ => BadRequest(ToProblemDetails(result.Error))
        };
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(RoomResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateRoomRequest request,
        CancellationToken ct)
    {
        var result = await updateRoomHandler.HandleAsync(request with { Id = id }, ct);
        if (result.IsSuccess) return Ok(result.Value);

        return result.Error.Type switch
        {
            ErrorType.NotFound => NotFound(ToProblemDetails(result.Error)),
            ErrorType.Conflict => Conflict(ToProblemDetails(result.Error)),
            _ => BadRequest(ToProblemDetails(result.Error))
        };
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await deleteRoomHandler.HandleAsync(new DeleteRoomRequest(id), ct);
        if (result.IsSuccess) return NoContent();
        return NotFound(ToProblemDetails(result.Error));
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
