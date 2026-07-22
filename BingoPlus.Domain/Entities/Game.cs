using System.Text.Json;

namespace BingoPlus.Domain.Entities;

public sealed class Game : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid RoomId { get; set; }
    public Guid? AgentId { get; set; }
    public GameStatus Status { get; set; } = GameStatus.WAITING;
    public decimal BetAmount { get; set; }
    public JsonDocument? CalledNumbers { get; set; }
    public string? WinningPattern { get; set; }
    public Guid? WinnerId { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}
