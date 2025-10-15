using Farm.Tanks.Domain;
using Microsoft.EntityFrameworkCore;

namespace Farm.Tanks.Infrastructure.Persistence;

public sealed class TanksDbContext : DbContext
{
    public TanksDbContext(DbContextOptions<TanksDbContext> options) : base(options) {}

    public DbSet<Tank> Tanks => Set<Tank>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tank>(b =>
        {
            b.ToTable("Tanks");
            b.HasKey(t => t.Id);
            b.Property(t => t.Name).HasMaxLength(100).IsRequired();
            b.Property(t => t.CapacityLiters).IsRequired();
            b.Property(t => t.CurrentLevelLiters).IsRequired();
            b.Property(t => t.LastReadingAt).IsRequired();
        });
    }
}
