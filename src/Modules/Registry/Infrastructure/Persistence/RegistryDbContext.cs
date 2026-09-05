using LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyNet.Modules.Registry.Infrastructure.Persistence;

public sealed class RegistryDbContext(DbContextOptions<RegistryDbContext> options, IEFCoreContextEnlistment? enlistment = null) 
    : EFCoreContext(options, enlistment)
{
    /// <summary>
    /// MCC-коды
    /// </summary>
    public DbSet<Mcc> Mcc { get; set; } = default!;

    /// <summary>
    /// MCC-категории
    /// </summary>
    public DbSet<MccGroup> Groups { get; set; } = default!;
}
