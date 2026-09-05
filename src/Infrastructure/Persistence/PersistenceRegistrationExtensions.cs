using System;
using LoyaltyNet.Infrastructure.Persistence.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace LoyaltyNet.Infrastructure.Persistence;

/// <summary>
/// 
/// </summary>
public static class PersistenceRegistrationExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IServiceCollection AddPersistenceCoreServices(
        this IServiceCollection services,
        IConfiguration configuration,
        string name = "DefaultConnection")
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var connectionString = configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Connection string '{name}' not found.");

        return services.AddPersistenceCoreServices(connectionString);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="services"></param>
    /// <param name="connectionString"></param>
    /// <returns></returns>
    public static IServiceCollection AddPersistenceCoreServices(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddNpgsqlDataSource(
            connectionString,
            ServiceLifetime.Scoped,
            ServiceLifetime.Singleton,
            serviceKey: null);

        services.TryAddScoped<IDbTransactionExecutor, DbTransactionManager>();
        services.TryAddScoped<DbTransactionManager>();
        //services.TryAddScoped<IDbTransactionContext>(sp => sp.GetRequiredService<DbTransactionManager>());

        return services;
    }
}
