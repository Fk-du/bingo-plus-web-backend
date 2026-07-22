using System.Text.Json;

namespace BingoPlus.Domain.Entities;

public sealed class GameCard : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public Guid PlayerId { get; set; }
    public int CardNumber { get; set; }
    public JsonDocument? Numbers { get; set; }
    public JsonDocument? MarkedNumbers { get; set; }
    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
}
