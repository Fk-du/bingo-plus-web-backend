using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Application.Features.AuthFeature;
using BingoPlus.Application.Features.AuthFeature.Login;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.UserFeature.UpdateUser;

public sealed class UpdateUserHandler(
    IRepository<User> userRepository,
    IUnitOfWork unitOfWork) : IHandler<UpdateUserRequest, Result<UserResponse>>
{
    public async Task<Result<UserResponse>> HandleAsync(UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);

        if (user is null)
            return UserErrors.UserNotFound;

        if (request.Name is not null)
            user.Name = request.Name;

        if (request.Email is not null)
            user.Email = request.Email;

        if (request.Phone is not null)
            user.Phone = request.Phone;

        if (request.AvatarUrl is not null)
            user.AvatarUrl = request.AvatarUrl;

        user.UpdatedOn = DateTime.UtcNow;

        await userRepository.UpdateAsync(user, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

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

public sealed record UpdateUserRequest(
    Guid Id,
    string? Name,
    string? Email,
    string? Phone,
    string? AvatarUrl);
