using System;
using System.Linq;
using LoyaltyNet.Shared;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;

/// <inheritdoc/>
public abstract class EFCoreContext : DbContext
{
    /// <summary>
    /// ctor
    /// </summary>
    /// <param name="options"></param>
    /// <param name="enlistment"></param>
    protected EFCoreContext(DbContextOptions options, IEFCoreContextEnlistment? enlistment = null)
        : base(options)
    {
        enlistment?.Enlist(this);

        SavingChanges += OnSavingChanges;
    }

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }

    private void OnSavingChanges(object? sender, SavingChangesEventArgs e)
    {
        var entries = ChangeTracker.Entries()
            .Where(entry => entry.State is EntityState.Modified or EntityState.Added);

        var now = DateTimeOffset.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.Entity is IAuditEntity entity)
            {
                entity.UpdatedAt = now;
                if (entry.State == EntityState.Added)
                {
                    entity.CreatedAt = now;
                }
            }
        }
    }
}
