namespace BingoPlus.Domain.Entities;

public sealed class GameChatMessage : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public Guid UserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "USER";
}
