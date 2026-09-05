using LoyaltyNet.Modules.Registry.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using LoyaltyNet.Infrastructure.Persistence;
using LoyaltyNet.Infrastructure.Mediator;
using LoyaltyNet.Infrastructure.BackgroundJobs;
using LoyaltyNet.Infrastructure.BackgroundJobs.Hangfire;

namespace LoyaltyNet.Web.Infrastructure.Configurations;

internal sealed class ServicesConfigurator : IApplicationConfigurator
{
    public int Order => 800;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient();
        services.AddHttpContextAccessor();

        services.AddMediator();
        services.AddRegistryModule();
        services.AddPersistenceCoreServices(configuration);

        services.AddBackgroundJobs(configure => configure.UseHangfire(cfg => cfg.UsePostgres("")));

        //services.AddApplicationServices();
    }

    public void ConfigureMiddleware(IApplicationBuilder builder) { }
}
