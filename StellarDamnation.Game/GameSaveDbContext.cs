using Microsoft.EntityFrameworkCore;

namespace StellarDamnation.Game;

public class GameSave
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class GameSaveDbContext : DbContext
{
    public DbSet<GameSave> Saves => Set<GameSave>();

    public GameSaveDbContext(DbContextOptions<GameSaveDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameSave>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
        });
    }
}