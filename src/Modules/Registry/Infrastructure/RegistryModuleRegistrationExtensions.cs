using LoyaltyNet.Infrastructure.Mediator;
using LoyaltyNet.Infrastructure.Persistence.EntityFrameworkCore;
using LoyaltyNet.Modules.Registry.Application;
using LoyaltyNet.Modules.Registry.Application.Commands.CreateMccGroup;
using LoyaltyNet.Modules.Registry.Domain.Repositories;
using LoyaltyNet.Modules.Registry.Domain.Services;
using LoyaltyNet.Modules.Registry.Infrastructure.Persistence;
using LoyaltyNet.Modules.Registry.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Modules.Registry.Infrastructure;

public static class RegistryModuleRegistrationExtensions
{
    public static void AddRegistryModule(this IServiceCollection services)
    {
        services.RegisterMediatorHandlersFromAssemblyContaining<CreateMccGroupCommand>();

        services.AddScoped<IMccService, MccService>();
        services.AddScoped<IMccGroupService, MccGroupService>();
        services.AddScoped<IMccQueryRepository, MccQueryRepository>();
        services.AddScoped<IMccRepository, MccRepository>();
        services.AddScoped<IMccGroupQueryRepository, MccGroupQueryRepository>();
        services.AddScoped<IMccGroupRepository, MccGroupRepository>();

        services.AddScoped<IRegistryUnitOfWork, RegistryUnitOfWork>();
        services.AddDbContext<RegistryDbContext>("references");
    }
}
