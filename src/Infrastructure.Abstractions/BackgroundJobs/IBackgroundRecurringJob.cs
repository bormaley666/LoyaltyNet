using System.Threading;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;

/// <summary>
/// Фоновая задача выполняемая по расписанию
/// </summary>
public interface IBackgroundRecurringJob
{
    /// <summary>
    /// Запускает логику фоновой операции
    /// </summary>
    /// <returns></returns>
    public Task ExecuteAsync(CancellationToken cancellationToken);
}
