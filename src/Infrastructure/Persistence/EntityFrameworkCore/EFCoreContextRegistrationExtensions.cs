using System;
using System.Linq;
using LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;

/// <summary>
/// 
/// </summary>
public static class EFCoreContextRegistrationExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TContext"></typeparam>
    /// <param name="services"></param>
    /// <param name="schema"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static IServiceCollection AddDbContext<TContext>(this IServiceCollection services, string schema)
        where TContext : EFCoreContext
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);

        if (services.Any(d => d.ServiceType == typeof(DbContextOptions<TContext>)))
        {
            throw new InvalidOperationException($"DbContext '{typeof(TContext).Name}' is already registered.");
        }

        var migrationsAssembly = typeof(TContext).Assembly.GetName().Name
            ?? throw new InvalidOperationException($"Cannot determine assembly name for '{typeof(TContext).Name}'.");

        services.TryAddScoped<EFCoreTransactionInterceptor>();

        services.AddDbContext<TContext>((sp, options) =>
        {
            var connection = sp.GetRequiredService<NpgsqlConnection>();
            var captureInterceptor = sp.GetRequiredService<EFCoreTransactionInterceptor>();

            options.UseNpgsql(connection, o =>
            {
                o.MigrationsAssembly(migrationsAssembly);
                o.MigrationsHistoryTable("__EFMigrationsHistory", schema);
            })
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(captureInterceptor);
        });

        return services;
    }
}
