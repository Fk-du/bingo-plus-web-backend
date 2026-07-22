namespace BingoPlus.Application.Features.AuthFeature.Register;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string Name,
    string? Phone,
    string? ReferralCode);

public sealed record RegisterResponse(string Token, Login.UserResponse User);
