using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Abstractions;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.UserFeature.GetUserBalance;

public sealed class GetUserBalanceHandler(
    IRepository<User> userRepository) : IHandler<GetUserBalanceRequest, Result<UserBalanceResponse>>
{
    public async Task<Result<UserBalanceResponse>> HandleAsync(GetUserBalanceRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);

        if (user is null)
            return UserErrors.UserNotFound;

        return new UserBalanceResponse(user.Id, user.Name, user.Balance);
    }
}

public sealed record GetUserBalanceRequest(Guid Id);

public sealed record UserBalanceResponse(Guid Id, string Name, decimal Balance);
