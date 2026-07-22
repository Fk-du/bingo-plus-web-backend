using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.GameFeature;

public static class GameErrors
{
    public static Error GameNotFound =>
        Error.NotFound("Game.NotFound", "Game not found");

    public static Error GameAlreadyStarted =>
        Error.Conflict("Game.AlreadyStarted", "Game has already been started");

    public static Error GameNotStarted =>
        Error.Failure("Game.NotStarted", "Game has not been started yet");

    public static Error GameAlreadyEnded =>
        Error.Conflict("Game.AlreadyEnded", "Game has already ended");

    public static Error AllNumbersCalled =>
        Error.Failure("Game.AllNumbersCalled", "All numbers have already been called");

    public static Error InvalidBetAmount =>
        Error.Validation("Game.InvalidBetAmount", "Bet amount must be greater than zero");
}
