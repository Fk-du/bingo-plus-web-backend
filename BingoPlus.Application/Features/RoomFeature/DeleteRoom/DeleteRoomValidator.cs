using FluentValidation;

namespace BingoPlus.Application.Features.RoomFeature.DeleteRoom;

public sealed class DeleteRoomValidator : AbstractValidator<DeleteRoomRequest>
{
    public DeleteRoomValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
