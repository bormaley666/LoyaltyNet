using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyNet.Infrastructure.Caching;

public interface ICacheBuilder
{
    public IServiceCollection Services { get; }
}
