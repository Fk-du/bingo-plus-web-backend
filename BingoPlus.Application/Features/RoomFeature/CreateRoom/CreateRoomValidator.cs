using FluentValidation;

namespace BingoPlus.Application.Features.RoomFeature.CreateRoom;

public sealed class CreateRoomValidator : AbstractValidator<CreateRoomRequest>
{
    public CreateRoomValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.MinPlayers)
            .GreaterThanOrEqualTo(1)
            .WithMessage("MinPlayers must be at least 1");

        RuleFor(x => x.MaxPlayers)
            .GreaterThanOrEqualTo(x => x.MinPlayers)
            .WithMessage("MaxPlayers must be greater than or equal to MinPlayers");

        RuleFor(x => x.EntryFee)
            .GreaterThanOrEqualTo(0)
            .WithMessage("EntryFee must be greater than or equal to zero");
    }
}
