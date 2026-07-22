using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.UserFeature;

public static class UserErrors
{
    public static Error UserNotFound =>
        Error.NotFound("User.NotFound", "User not found");
}
