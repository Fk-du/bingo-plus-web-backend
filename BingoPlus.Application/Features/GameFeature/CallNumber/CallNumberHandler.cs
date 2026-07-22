using System.Text.Json;
using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.GameFeature.CallNumber;

public sealed class CallNumberHandler(
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<CallNumberRequest, CallNumberResponse>
{
    private static readonly Random _random = new();

    public async Task<CallNumberResponse> HandleAsync(CallNumberRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.Id, cancellationToken);

        if (game is null)
        {
            throw new ArgumentException("Game not found");
        }

        if (game.Status != GameStatus.CALLED)
        {
            throw new InvalidOperationException("Game has not been started yet");
        }

        var calledNumbers = game.CalledNumbers is not null
            ? JsonSerializer.Deserialize<List<int>>(game.CalledNumbers.RootElement.GetRawText()) ?? new List<int>()
            : new List<int>();

        var availableNumbers = Enumerable.Range(1, 75).Except(calledNumbers).ToList();

        if (availableNumbers.Count == 0)
        {
            throw new InvalidOperationException("All numbers have already been called");
        }

        var calledNumber = availableNumbers[_random.Next(availableNumbers.Count)];
        calledNumbers.Add(calledNumber);

        game.CalledNumbers = JsonDocument.Parse(JsonSerializer.Serialize(calledNumbers));

        await gameRepository.UpdateAsync(game, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new CallNumberResponse(
            game.Id,
            game.Status,
            calledNumber,
            JsonSerializer.Serialize(calledNumbers));
    }
}
