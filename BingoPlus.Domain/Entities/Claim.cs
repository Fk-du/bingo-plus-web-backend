using System.Text.Json;

namespace BingoPlus.Domain.Entities;

public sealed class Claim : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public Guid PlayerId { get; set; }
    public string Pattern { get; set; } = string.Empty;
    public ClaimStatus Status { get; set; } = ClaimStatus.PENDING;
    public JsonDocument? CalledNumbersSnapshot { get; set; }
}
