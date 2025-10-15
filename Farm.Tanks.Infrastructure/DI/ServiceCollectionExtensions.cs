using Farm.Tanks.Application.Abstractions;
using Farm.Tanks.Application.Services;
using Farm.Tanks.Domain;
using Farm.Tanks.Domain.Repositories;
using Farm.Tanks.Infrastructure.Persistence;
using Farm.Tanks.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Farm.Tanks.Infrastructure.DI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTankInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default") ?? "Data Source=tanks.db";

        services.AddDbContext<TanksDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ITankRepository, TankRepository>();

        // Domain services
        services.AddSingleton<ITankStatusRule>(new CriticalLevelRule());
        services.AddSingleton<ITankStatusRule>(new WarningLevelRule());
        services.AddSingleton<ITankStatusRule>(new NormalLevelRule());
        services.AddSingleton<ITankStatusEvaluator>(sp =>
        {
            var rules = sp.GetServices<ITankStatusRule>();
            return new TankStatusEvaluator(rules);
        });

        // Application services
        services.AddScoped<ITankQueries, TankQueries>();
        services.AddScoped<ITankCommands, TankCommands>();

        return services;
    }
}
