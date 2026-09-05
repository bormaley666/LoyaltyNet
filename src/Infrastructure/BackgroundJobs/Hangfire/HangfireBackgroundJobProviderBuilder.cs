using System;
using Hangfire;
using Hangfire.PostgreSql;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Hangfire;

public sealed class HangfireBackgroundJobProviderBuilder
{
    private Action<IGlobalConfiguration>? _configureStorage;

    internal void Build(IGlobalConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        if (_configureStorage is null)
        {
            throw new InvalidOperationException(
                "Hangfire storage is not configured. Call UsePostgres() or another storage configuration method");
        }

        configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings();

        _configureStorage(configuration);
    }

    public HangfireBackgroundJobProviderBuilder UsePostgres(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        if (_configureStorage is not null)
        {
            throw new InvalidOperationException(
                "Hangfire storage has already been configured. Only one storage provider can be registered.");
        }

        _configureStorage = configuration =>
        {
            configuration.UsePostgreSqlStorage(
                bootstrapperOptions => bootstrapperOptions.UseNpgsqlConnection(connectionString),
                new PostgreSqlStorageOptions());
        };

        return this;
    }
}
