using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Features.GameFeature.CallNumber;
using BingoPlus.Application.Features.GameFeature.CreateGame;
using BingoPlus.Application.Features.GameFeature.EndGame;
using BingoPlus.Application.Features.GameFeature.GetAllGames;
using BingoPlus.Application.Features.GameFeature.GetGameById;
using BingoPlus.Application.Features.GameFeature.StartGame;
using BingoPlus.Application.Features.GameFeature.UpdateGame;
using BingoPlus.Domain.Abstractions.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BingoPlus.WebApi.Controllers.Games;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GameController(
    IHandler<GetAllGamesRequest, List<GetAllGamesResponse>> getAllGamesHandler,
    IHandler<GetGameByIdRequest, GetGameByIdResponse> getGameByIdHandler,
    IHandler<CreateGameRequest, CreateGameResponse> createGameHandler,
    IHandler<UpdateGameRequest, UpdateGameResponse> updateGameHandler,
    IHandler<StartGameRequest, StartGameResponse> startGameHandler,
    IHandler<CallNumberRequest, CallNumberResponse> callNumberHandler,
    IHandler<EndGameRequest, EndGameResponse> endGameHandler) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<GetAllGamesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await getAllGamesHandler.HandleAsync(new GetAllGamesRequest(), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GetGameByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getGameByIdHandler.HandleAsync(new GetGameByIdRequest(id), ct);
        if (result is null)
            return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateGameResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateGameRequest request,
        CancellationToken ct)
    {
        var result = await createGameHandler.HandleAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UpdateGameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateGameRequest request,
        CancellationToken ct)
    {
        var result = await updateGameHandler.HandleAsync(request with { Id = id }, ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/start")]
    [ProducesResponseType(typeof(StartGameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Start(Guid id, CancellationToken ct)
    {
        var result = await startGameHandler.HandleAsync(new StartGameRequest(id), ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/call-number")]
    [ProducesResponseType(typeof(CallNumberResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CallNumber(Guid id, CancellationToken ct)
    {
        var result = await callNumberHandler.HandleAsync(new CallNumberRequest(id), ct);
        return Ok(result);
    }

    [HttpPost("{id:guid}/end")]
    [ProducesResponseType(typeof(EndGameResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> End(
        Guid id,
        [FromBody] EndGameRequest request,
        CancellationToken ct)
    {
        var result = await endGameHandler.HandleAsync(request with { Id = id }, ct);
        return Ok(result);
    }
}
