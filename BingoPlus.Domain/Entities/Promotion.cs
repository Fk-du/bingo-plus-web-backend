namespace BingoPlus.Domain.Entities;

public sealed class Promotion : AuditableEntity
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public decimal BonusAmount { get; set; }
    public decimal MinDeposit { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid CreatedBy { get; set; }
}
