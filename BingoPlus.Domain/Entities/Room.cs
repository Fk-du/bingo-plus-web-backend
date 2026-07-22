namespace BingoPlus.Domain.Entities;

public sealed class Room : AuditableEntity
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int MinPlayers { get; set; } = 2;
    public int MaxPlayers { get; set; } = 50;
    public decimal EntryFee { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid CreatedBy { get; set; }
}
