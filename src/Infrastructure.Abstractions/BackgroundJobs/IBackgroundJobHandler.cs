using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;

public interface IBackgroundJobHandler<in TJob>
    where TJob : IBackgroundJob
{
    public Task HandleAsync(TJob job, CancellationToken cancellationToken);
}
