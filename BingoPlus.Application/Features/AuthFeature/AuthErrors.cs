using BingoPlus.Domain.Abstractions.Errors;

namespace BingoPlus.Application.Features.AuthFeature;

public static class AuthErrors
{
    public static Error InvalidCredentials =>
        Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password");

    public static Error EmailTaken =>
        Error.Conflict("Auth.EmailTaken", "A user with this email already exists");

    public static Error UserNotFound =>
        Error.NotFound("Auth.UserNotFound", "User not found");
}
