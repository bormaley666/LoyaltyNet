using LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;
using LoyaltyNet.Modules.Registry.Application;

namespace LoyaltyNet.Modules.Registry.Infrastructure.Persistence;

public sealed class RegistryUnitOfWork(RegistryDbContext context) 
    : EFCoreUnitOfWork<RegistryDbContext>(context), IRegistryUnitOfWork;
