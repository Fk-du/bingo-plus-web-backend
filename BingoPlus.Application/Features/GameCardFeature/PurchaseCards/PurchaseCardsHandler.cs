using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;
using System.Text.Json;

namespace BingoPlus.Application.Features.GameCardFeature.PurchaseCards;

public sealed class PurchaseCardsHandler(
    IRepository<GameCard> cardRepository,
    IRepository<Game> gameRepository,
    IUnitOfWork unitOfWork) : IHandler<PurchaseCardsRequest, PurchaseCardsResponse>
{
    public async Task<PurchaseCardsResponse> HandleAsync(PurchaseCardsRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken);
        if (game is null)
        {
            throw new ArgumentException(GameCardErrors.GameNotFound.Description);
        }

        var existingCards = await cardRepository.GetAllAsync(cancellationToken);
        var existingCount = existingCards.Count(c => c.GameId == request.GameId && c.PlayerId == request.PlayerId);
        var cards = new List<GameCard>();

        for (int i = 1; i <= request.Quantity; i++)
        {
            var card = new GameCard
            {
                Id = Guid.NewGuid(),
                GameId = request.GameId,
                PlayerId = request.PlayerId,
                CardNumber = existingCount + i,
                Numbers = GenerateCardNumbers(),
                MarkedNumbers = null,
                PurchasedAt = DateTime.UtcNow,
                CreatedOn = DateTime.UtcNow,
            };

            cards.Add(card);
        }

        await cardRepository.AddRangeAsync(cards, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return new PurchaseCardsResponse(
            request.GameId,
            cards.Select(c => new CardResponse(
                c.Id,
                c.GameId,
                c.PlayerId,
                c.CardNumber,
                c.Numbers,
                c.PurchasedAt)).ToList());
    }

    private static JsonDocument GenerateCardNumbers()
    {
        var rng = Random.Shared;
        var columns = new int[5][];
        for (int col = 0; col < 5; col++)
        {
            var min = col * 15 + 1;
            var max = min + 14;
            var picked = Enumerable.Range(min, max - min + 1)
                .OrderBy(_ => rng.Next())
                .Take(5)
                .ToArray();
            columns[col] = picked;
        }

        var grid = new int[5, 5];
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                grid[row, col] = columns[col][row];
            }
        }

        grid[2, 2] = 0;

        var result = new List<int>();
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                result.Add(grid[row, col]);
            }
        }

        return JsonDocument.Parse(JsonSerializer.Serialize(result));
    }
}
