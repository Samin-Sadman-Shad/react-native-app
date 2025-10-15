namespace Farm.Tanks.Domain;

public enum TankStatus
{
    Unknown = 0,
    Normal = 1,
    Warning = 2,
    Critical = 3
}

public sealed class Tank
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double CapacityLiters { get; set; }
    public double CurrentLevelLiters { get; set; }
    public DateTimeOffset LastReadingAt { get; set; }
}

public interface ITankStatusRule
{
    bool AppliesTo(Tank tank);
    TankStatus Evaluate(Tank tank);
    int Priority { get; }
}

public sealed class CriticalLevelRule : ITankStatusRule
{
    private readonly double _thresholdPercent;
    public int Priority => 100; // higher means applied first

    public CriticalLevelRule(double thresholdPercent = 10)
    {
        _thresholdPercent = thresholdPercent;
    }

    public bool AppliesTo(Tank tank)
    {
        if (tank.CapacityLiters <= 0) return false;
        var pct = tank.CurrentLevelLiters / tank.CapacityLiters * 100.0;
        return pct <= _thresholdPercent;
    }

    public TankStatus Evaluate(Tank tank) => TankStatus.Critical;
}

public sealed class WarningLevelRule : ITankStatusRule
{
    private readonly double _thresholdPercent;
    public int Priority => 50;

    public WarningLevelRule(double thresholdPercent = 25)
    {
        _thresholdPercent = thresholdPercent;
    }

    public bool AppliesTo(Tank tank)
    {
        if (tank.CapacityLiters <= 0) return false;
        var pct = tank.CurrentLevelLiters / tank.CapacityLiters * 100.0;
        return pct <= _thresholdPercent && pct > 10; // avoid overlapping with CriticalLevelRule default
    }

    public TankStatus Evaluate(Tank tank) => TankStatus.Warning;
}

public sealed class NormalLevelRule : ITankStatusRule
{
    public int Priority => 0;
    public bool AppliesTo(Tank tank) => true;
    public TankStatus Evaluate(Tank tank) => TankStatus.Normal;
}

public interface ITankStatusEvaluator
{
    TankStatus GetStatus(Tank tank);
}

public sealed class TankStatusEvaluator : ITankStatusEvaluator
{
    private readonly IReadOnlyList<ITankStatusRule> _rules;

    public TankStatusEvaluator(IEnumerable<ITankStatusRule> rules)
    {
        _rules = rules
            .OrderByDescending(r => r.Priority)
            .ToList();
    }

    public TankStatus GetStatus(Tank tank)
    {
        foreach (var rule in _rules)
        {
            if (rule.AppliesTo(tank))
            {
                return rule.Evaluate(tank);
            }
        }
        return TankStatus.Unknown;
    }
}
