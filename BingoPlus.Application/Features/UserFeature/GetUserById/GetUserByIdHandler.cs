using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.UserFeature.GetUserById;

public sealed class GetUserByIdHandler(
    IRepository<User> userRepository) : IHandler<GetUserByIdRequest, Result<UserResponse>>
{
    public async Task<Result<UserResponse>> HandleAsync(GetUserByIdRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);

        if (user is null)
            return UserErrors.UserNotFound;

        return new UserResponse(
            user.Id,
            user.Email,
            user.Phone,
            user.Name,
            user.Role.ToString(),
            user.Balance,
            user.ReferralCode,
            user.AvatarUrl);
    }
}

public sealed record GetUserByIdRequest(Guid Id);

public sealed record UserResponse(
    Guid Id,
    string? Email,
    string? Phone,
    string Name,
    string Role,
    decimal Balance,
    string? ReferralCode,
    string? AvatarUrl);
