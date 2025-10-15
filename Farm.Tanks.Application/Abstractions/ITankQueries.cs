using Farm.Tanks.Application.DTOs.Tanks;

namespace Farm.Tanks.Application.Abstractions;

public interface ITankQueries
{
    Task<IReadOnlyList<TankListItemQueryDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TankListItemQueryDto>> ListCriticalAsync(CancellationToken cancellationToken = default);
    Task<TankDetailQueryDto?> GetDetailAsync(Guid id, CancellationToken cancellationToken = default);
}
