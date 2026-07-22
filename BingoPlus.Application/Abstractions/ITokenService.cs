using BingoPlus.Domain.Entities;

namespace BingoPlus.Application.Abstractions;

public interface ITokenService
{
    string GenerateToken(User user);
}
