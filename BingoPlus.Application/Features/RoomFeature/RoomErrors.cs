using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.RoomFeature;

public static class RoomErrors
{
    public static Error NotFound =>
        Error.NotFound("Room.NotFound", "Room not found");

    public static Error NameTaken =>
        Error.Conflict("Room.NameTaken", "A room with this name already exists");

    public static Error InvalidPlayerRange =>
        Error.Validation("Room.InvalidPlayerRange", "MinPlayers must be less than or equal to MaxPlayers");

    public static Error InvalidEntryFee =>
        Error.Validation("Room.InvalidEntryFee", "EntryFee must be greater than or equal to zero");
}
