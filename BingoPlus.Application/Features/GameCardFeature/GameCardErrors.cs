using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.GameCardFeature;

public static class GameCardErrors
{
    public static Error GameNotFound =>
        Error.NotFound("GameCard.GameNotFound", "Game not found");

    public static Error PlayerNotFound =>
        Error.NotFound("GameCard.PlayerNotFound", "Player not found");

    public static Error CardNotFound =>
        Error.NotFound("GameCard.CardNotFound", "Card not found");

    public static Error CardAlreadyMarked =>
        Error.Conflict("GameCard.CardAlreadyMarked", "Number already marked on this card");

    public static Error InvalidNumber =>
        Error.Validation("GameCard.InvalidNumber", "Number is not valid for this card");

    public static Error PurchaseNotAllowed =>
        Error.Failure("GameCard.PurchaseNotAllowed", "Cannot purchase cards for this game");
}
