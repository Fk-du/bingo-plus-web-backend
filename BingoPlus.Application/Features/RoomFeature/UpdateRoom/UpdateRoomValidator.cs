using FluentValidation;

namespace BingoPlus.Application.Features.RoomFeature.UpdateRoom;

public sealed class UpdateRoomValidator : AbstractValidator<UpdateRoomRequest>
{
    public UpdateRoomValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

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
