using Farm.Tanks.Domain;
using Farm.Tanks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Farm.Tanks.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(TanksDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);

        if (await db.Tanks.AnyAsync(cancellationToken)) return;

        var now = DateTimeOffset.UtcNow;
        var tanks = Enumerable.Range(1, 100).Select(i => new Tank
        {
            Id = Guid.NewGuid(),
            Name = $"Tank {i:000}",
            CapacityLiters = 1000,
            CurrentLevelLiters = 500 + Random.Shared.Next(-400, 400),
            LastReadingAt = now.AddHours(-1)
        }).ToList();

        await db.Tanks.AddRangeAsync(tanks, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
