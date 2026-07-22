using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;
using System.Security.Claims;

namespace BingoPlus.Application.Features.AuthFeature.Me;

public sealed class MeHandler(
    IRepository<User> userRepository) : IHandler<MeRequest, Login.UserResponse>
{
    public async Task<Login.UserResponse> HandleAsync(MeRequest request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        var user = users.FirstOrDefault(u => u.Id == request.UserId);

        if (user is null)
        {
            throw new ArgumentException("User not found");
        }

        return user.ToResponse();
    }
}

public sealed record MeRequest(Guid UserId);
