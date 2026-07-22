using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Application.Features.AuthFeature;
using BingoPlus.Application.Features.AuthFeature.Login;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.UserFeature.GetAllUsers;

public sealed class GetAllUsersHandler(
    IRepository<User> userRepository) : IHandler<GetAllUsersRequest, Result<IEnumerable<UserResponse>>>
{
    public async Task<Result<IEnumerable<UserResponse>>> HandleAsync(GetAllUsersRequest request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);

        var response = users.Select(u => new UserResponse(
            u.Id,
            u.Email,
            u.Phone,
            u.Name,
            u.Role.ToString(),
            u.Balance,
            u.ReferralCode,
            u.AvatarUrl));

        return Result.Success(response);
    }
}

public sealed record GetAllUsersRequest();
