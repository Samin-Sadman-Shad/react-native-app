namespace Farm.Tanks.Domain.Repositories;

public interface ITankRepository
{
    Task<IReadOnlyList<Tank>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tank>> ListCriticalAsync(double criticalThresholdPercent, CancellationToken cancellationToken = default);
    Task<Tank?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpsertReadingAsync(Guid tankId, double levelLiters, DateTimeOffset readingAt, CancellationToken cancellationToken = default);
}
