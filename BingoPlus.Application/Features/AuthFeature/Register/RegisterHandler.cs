using BingoPlus.Application.Abstractions;
using BingoPlus.Application.Abstractions.Data;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Features.AuthFeature.Register;

public sealed class RegisterHandler(
    IRepository<User> userRepository,
    IUnitOfWork unitOfWork,
    ITokenService tokenService) : IHandler<RegisterRequest, RegisterResponse>
{
    public async Task<RegisterResponse> HandleAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        if (users.Any(u => u.Email != null && u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("A user with this email already exists");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Name = request.Name,
            Phone = request.Phone,
            Role = UserRole.Player,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Balance = 0,
            ReferralCode = GenerateReferralCode(),
            ReferredBy = null,
            AvatarUrl = null,
            CreatedOn = DateTime.UtcNow,
        };

        await userRepository.AddAsync(user, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        var token = tokenService.GenerateToken(user);

        return new RegisterResponse(token, user.ToResponse());
    }

    private static string GenerateReferralCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        return new string(Enumerable.Range(0, 8)
            .Select(_ => chars[random.Next(chars.Length)])
            .ToArray());
    }
}
