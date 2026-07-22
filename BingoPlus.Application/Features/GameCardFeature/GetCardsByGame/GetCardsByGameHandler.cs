using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;
using System.Text.Json;

namespace BingoPlus.Application.Features.GameCardFeature.GetCardsByGame;

public sealed class GetCardsByGameHandler(
    IRepository<GameCard> cardRepository,
    IRepository<Game> gameRepository) : IHandler<GetCardsByGameRequest, GetCardsByGameResponse>
{
    public async Task<GetCardsByGameResponse> HandleAsync(GetCardsByGameRequest request, CancellationToken cancellationToken)
    {
        var game = await gameRepository.GetByIdAsync(request.GameId, cancellationToken);
        if (game is null)
        {
            throw new ArgumentException(GameCardErrors.GameNotFound.Description);
        }

        var allCards = await cardRepository.GetAllAsync(cancellationToken);
        var playerCards = allCards
            .Where(c => c.GameId == request.GameId && c.PlayerId == request.PlayerId)
            .Select(c => new PurchaseCards.CardResponse(
                c.Id,
                c.GameId,
                c.PlayerId,
                c.CardNumber,
                c.Numbers,
                c.PurchasedAt))
            .ToList();

        return new GetCardsByGameResponse(request.GameId, playerCards);
    }
}
