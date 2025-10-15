using Farm.Tanks.Domain;
using Farm.Tanks.Domain.Repositories;
using Farm.Tanks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Farm.Tanks.Infrastructure.Repositories;

public sealed class TankRepository : ITankRepository
{
    private readonly TanksDbContext _db;

    public TankRepository(TanksDbContext db)
    {
        _db = db;
    }

    public async Task<Tank?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _db.Tanks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Tank>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Tanks.AsNoTracking().OrderBy(t => t.Name).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Tank>> ListCriticalAsync(double criticalThresholdPercent, CancellationToken cancellationToken = default)
    {
        return await _db.Tanks.AsNoTracking()
            .Where(t => t.CapacityLiters > 0 && (t.CurrentLevelLiters / t.CapacityLiters * 100.0) <= criticalThresholdPercent)
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task UpsertReadingAsync(Guid tankId, double levelLiters, DateTimeOffset readingAt, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Tanks.FirstOrDefaultAsync(t => t.Id == tankId, cancellationToken);
        if (entity is null)
        {
            var shortId = tankId.ToString().Substring(0, 8);
            entity = new Tank
            {
                Id = tankId,
                Name = "Tank " + shortId,
                CapacityLiters = 1000,
                CurrentLevelLiters = levelLiters,
                LastReadingAt = readingAt
            };
            _db.Tanks.Add(entity);
        }
        else
        {
            entity.CurrentLevelLiters = levelLiters;
            entity.LastReadingAt = readingAt;
        }
        await _db.SaveChangesAsync(cancellationToken);
    }
}
