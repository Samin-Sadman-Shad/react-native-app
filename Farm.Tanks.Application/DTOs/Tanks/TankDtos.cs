namespace Farm.Tanks.Application.DTOs.Tanks;

public sealed record TankListItemQueryDto(
    Guid Id,
    string Name,
    double CapacityLiters,
    double CurrentLevelLiters,
    double FillPercent,
    string Status
);

public sealed record TankDetailQueryDto(
    Guid Id,
    string Name,
    double CapacityLiters,
    double CurrentLevelLiters,
    double FillPercent,
    string Status,
    DateTimeOffset LastReadingAt
);

public sealed record TankReadingCommandDto(
    Guid TankId,
    double CurrentLevelLiters,
    DateTimeOffset ReadingAt
);
