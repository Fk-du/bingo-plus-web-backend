using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;
using System.Text.Json;

namespace BingoPlus.Application.Features.GameCardFeature.MarkNumber;

public sealed class MarkNumberHandler(
    IRepository<GameCard> cardRepository,
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<MarkNumberRequest, MarkNumberResponse>
{
    public async Task<MarkNumberResponse> HandleAsync(MarkNumberRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken);
        if (game is null)
        {
            throw new ArgumentException(GameCardErrors.GameNotFound.Description);
        }

        var card = await cardRepository.GetByIdAsync(request.CardId, cancellationToken);
        if (card is null)
        {
            throw new ArgumentException(GameCardErrors.CardNotFound.Description);
        }

        if (card.GameId != request.GameId)
        {
            throw new ArgumentException(GameCardErrors.CardNotFound.Description);
        }

        var markedNumbers = card.MarkedNumbers is not null
            ? JsonSerializer.Deserialize<List<int>>(card.MarkedNumbers.RootElement.GetRawText()) ?? new List<int>()
            : new List<int>();

        if (markedNumbers.Contains(request.Number))
        {
            throw new ArgumentException(GameCardErrors.CardAlreadyMarked.Description);
        }

        markedNumbers.Add(request.Number);
        card.MarkedNumbers = JsonDocument.Parse(JsonSerializer.Serialize(markedNumbers));

        await cardRepository.UpdateAsync(card, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new MarkNumberResponse(card.Id, card.MarkedNumbers, false);
    }
}
