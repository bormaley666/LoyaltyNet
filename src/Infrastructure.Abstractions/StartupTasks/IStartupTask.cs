using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.StartupTasks.Abstractions;

public interface IStartupTask
{
    public Task ExecuteAsync(CancellationToken cancellationToken);
}
