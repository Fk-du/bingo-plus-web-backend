using Microsoft.EntityFrameworkCore;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Infrastructure.Database;

public class ApplicationDbContext(DbContextOptions options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<GameCard> GameCards => Set<GameCard>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Referral> Referrals => Set<Referral>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<GameChatMessage> GameChatMessages => Set<GameChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Email).IsUnique().HasFilter("\"Email\" IS NOT NULL");
            e.HasIndex(u => u.Phone).IsUnique().HasFilter("\"Phone\" IS NOT NULL");
            e.HasIndex(u => u.ReferralCode).IsUnique().HasFilter("\"ReferralCode\" IS NOT NULL");
            e.Property(u => u.Balance).HasColumnType("decimal(18,2)");
            e.Property(u => u.Name).HasMaxLength(200);
            e.Property(u => u.Email).HasMaxLength(300);
            e.Property(u => u.Phone).HasMaxLength(20);
            e.Property(u => u.ReferralCode).HasMaxLength(20);
            e.Property(u => u.AvatarUrl).HasMaxLength(500);
            e.Property(u => u.PasswordHash).HasMaxLength(500);
        });

        modelBuilder.Entity<Room>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Name).HasMaxLength(200);
            e.Property(r => r.Description).HasMaxLength(1000);
            e.Property(r => r.EntryFee).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Game>(e =>
        {
            e.HasKey(g => g.Id);
            e.HasIndex(g => g.RoomId);
            e.HasIndex(g => g.Status);
            e.Property(g => g.BetAmount).HasColumnType("decimal(18,2)");
            e.Property(g => g.WinningPattern).HasMaxLength(100);
            e.Ignore(g => g.CalledNumbers);
        });

        modelBuilder.Entity<GameCard>(e =>
        {
            e.HasKey(gc => gc.Id);
            e.HasIndex(gc => new { gc.GameId, gc.PlayerId });
            e.Ignore(gc => gc.Numbers);
            e.Ignore(gc => gc.MarkedNumbers);
        });

        modelBuilder.Entity<Transaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.HasIndex(t => new { t.UserId, t.Type });
            e.HasIndex(t => t.Status);
            e.Property(t => t.Amount).HasColumnType("decimal(18,2)");
            e.Property(t => t.ProofUrl).HasMaxLength(500);
            e.Property(t => t.Notes).HasMaxLength(2000);
        });

        modelBuilder.Entity<Claim>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => new { c.GameId, c.PlayerId });
            e.Property(c => c.Pattern).HasMaxLength(100);
            e.Ignore(c => c.CalledNumbersSnapshot);
        });

        modelBuilder.Entity<Referral>(e =>
        {
            e.HasKey(r => r.Id);
            e.HasIndex(r => r.ReferrerId);
            e.Property(r => r.Status).HasMaxLength(50);
        });

        modelBuilder.Entity<Promotion>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Title).HasMaxLength(200);
            e.Property(p => p.Description).HasMaxLength(2000);
            e.Property(p => p.BonusAmount).HasColumnType("decimal(18,2)");
            e.Property(p => p.MinDeposit).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Notification>(e =>
        {
            e.HasKey(n => n.Id);
            e.HasIndex(n => new { n.UserId, n.IsRead });
            e.Property(n => n.Title).HasMaxLength(200);
            e.Property(n => n.Message).HasMaxLength(2000);
            e.Property(n => n.Type).HasMaxLength(50);
        });

        modelBuilder.Entity<GameChatMessage>(e =>
        {
            e.HasKey(gcm => gcm.Id);
            e.HasIndex(gcm => gcm.GameId);
            e.Property(gcm => gcm.Message).HasMaxLength(2000);
            e.Property(gcm => gcm.Type).HasMaxLength(50);
        });
    }
}
