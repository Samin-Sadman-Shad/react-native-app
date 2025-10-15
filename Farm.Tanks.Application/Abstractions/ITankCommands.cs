using Farm.Tanks.Application.DTOs.Tanks;

namespace Farm.Tanks.Application.Abstractions;

public interface ITankCommands
{
    Task UpsertReadingAsync(TankReadingCommandDto dto, CancellationToken cancellationToken = default);
}