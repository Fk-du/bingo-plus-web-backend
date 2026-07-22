namespace BingoPlus.Domain.Entities;

public sealed class Referral : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid ReferrerId { get; set; }
    public Guid ReferredId { get; set; }
    public string Status { get; set; } = "pending";
}
