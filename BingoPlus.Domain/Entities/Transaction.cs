namespace BingoPlus.Domain.Entities;

public sealed class Transaction : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.PENDING;
    public string? ProofUrl { get; set; }
    public string? Notes { get; set; }
}
