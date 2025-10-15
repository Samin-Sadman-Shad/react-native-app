using Farm.Tanks.Application.Abstractions;
using Farm.Tanks.Application.DTOs.Tanks;
using Farm.Tanks.Domain;
using Farm.Tanks.Domain.Repositories;

namespace Farm.Tanks.Application.Services;

public sealed class TankQueries : ITankQueries
{
    private readonly ITankRepository _repository;
    private readonly ITankStatusEvaluator _statusEvaluator;

    public TankQueries(ITankRepository repository, ITankStatusEvaluator statusEvaluator)
    {
        _repository = repository;
        _statusEvaluator = statusEvaluator;
    }

    public async Task<IReadOnlyList<TankListItemQueryDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var tanks = await _repository.ListAsync(cancellationToken);
        return tanks.Select(MapToListItem).ToList();
    }

    public async Task<IReadOnlyList<TankListItemQueryDto>> ListCriticalAsync(CancellationToken cancellationToken = default)
    {
        var tanks = await _repository.ListCriticalAsync(10, cancellationToken);
        return tanks.Select(MapToListItem).ToList();
    }

    public async Task<TankDetailQueryDto?> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tank = await _repository.GetByIdAsync(id, cancellationToken);
        if (tank is null) return null;
        var status = _statusEvaluator.GetStatus(tank).ToString();
        var fillPercent = tank.CapacityLiters <= 0 ? 0 : Math.Round(tank.CurrentLevelLiters / tank.CapacityLiters * 100.0, 2);
        return new TankDetailQueryDto(
            tank.Id,
            tank.Name,
            tank.CapacityLiters,
            tank.CurrentLevelLiters,
            fillPercent,
            status,
            tank.LastReadingAt
        );
    }

    private TankListItemQueryDto MapToListItem(Tank tank)
    {
        var status = _statusEvaluator.GetStatus(tank).ToString();
        var fillPercent = tank.CapacityLiters <= 0 ? 0 : Math.Round(tank.CurrentLevelLiters / tank.CapacityLiters * 100.0, 2);
        return new TankListItemQueryDto(
            tank.Id,
            tank.Name,
            tank.CapacityLiters,
            tank.CurrentLevelLiters,
            fillPercent,
            status
        );
    }
}

public sealed class TankCommands : ITankCommands
{
    private readonly ITankRepository _repository;

    public TankCommands(ITankRepository repository)
    {
        _repository = repository;
    }

    public async Task UpsertReadingAsync(TankReadingCommandDto dto, CancellationToken cancellationToken = default)
    {
        await _repository.UpsertReadingAsync(dto.TankId, dto.CurrentLevelLiters, dto.ReadingAt, cancellationToken);
    }
}
