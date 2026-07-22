using FluentValidation;

namespace BingoPlus.Application.Features.GameFeature.CreateGame;

public sealed class CreateGameValidator : AbstractValidator<CreateGameRequest>
{
    public CreateGameValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty();

        RuleFor(x => x.BetAmount)
            .GreaterThan(0);
    }
}
