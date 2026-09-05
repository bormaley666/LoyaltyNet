using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Modules.Registry.Application;

public interface IRegistryUnitOfWork
{
    public Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
