namespace BingoPlus.Application.Features.AuthFeature.Login;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(string Token, UserResponse User);

public sealed record UserResponse(
    Guid Id,
    string? Email,
    string? Phone,
    string Name,
    string Role,
    decimal Balance,
    string? ReferralCode,
    string? AvatarUrl);
