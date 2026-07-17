using Microsoft.EntityFrameworkCore;
using BingoPlus.Domain.Entities;

namespace BingoPlus.Infrastructure.Database;

public class ApplicationDbContext(DbContextOptions options)
 : DbContext(options)
{
    public DbSet<Book> Books { get; set; } = null!;
}
