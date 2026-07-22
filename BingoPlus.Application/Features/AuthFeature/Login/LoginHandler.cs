using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.AuthFeature.Login;

public sealed class LoginHandler(
    IRepository<User> userRepository,
    ITokenService tokenService) : IHandler<LoginRequest, LoginResponse>
{
    public async Task<LoginResponse> HandleAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        var foundUser = users.FirstOrDefault(u =>
            u.Email != null && u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));

        if (foundUser is null || foundUser.PasswordHash is null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, foundUser.PasswordHash))
        {
            throw new ArgumentException("Invalid credentials");
        }

        var token = tokenService.GenerateToken(foundUser);

        return new LoginResponse(
            token,
            foundUser.ToResponse());
    }
}
