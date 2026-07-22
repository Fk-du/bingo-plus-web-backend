using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.AuthFeature;

public static class UserMappings
{
    public static Login.UserResponse ToResponse(this User user) =>
        new(
            user.Id,
            user.Email,
            user.Phone,
            user.Name,
            user.Role.ToString(),
            user.Balance,
            user.ReferralCode,
            user.AvatarUrl);
}
