namespace BingoPlus.Domain.Entities;

public sealed class User : AuditableEntity
{
    public Guid Id { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public required string Name { get; set; }
    public UserRole Role { get; set; } = UserRole.Player;
    public decimal Balance { get; set; }
    public string? ReferralCode { get; set; }
    public Guid? ReferredBy { get; set; }
    public string? AvatarUrl { get; set; }
    public string? PasswordHash { get; set; }
}
