using System;
using System.Threading.Tasks;

namespace LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;

/// <summary>
/// Планировщик фоновых задач
/// </summary>
public interface IBackgroundJobScheduler
{
    /// <summary>
    /// Ставит задачу в очередь на немедленное выполнение
    /// </summary>
    /// <typeparam name="TJob">Тип асинхронной фоновой задачи</typeparam>
    /// <param name="job">Асинхронная фоновая задача</param>
    /// <param name="priority">Приоритет выполнения фоновой задачи</param>
    /// <returns></returns>
    public Task<string> EnqueueAsync<TJob>(TJob job, BackgroundJobPriority? priority = default)
        where TJob : IBackgroundJob;

    /// <summary>
    /// Ставит задачу в очередь на выполнение через заданный промежуток времени
    /// </summary>
    /// <typeparam name="TJob">Тип асинхронной фоновой задачи</typeparam>
    /// <param name="job">Асинхронная фоновая задача</param>
    /// <param name="delay">Временная задержка перед постановкой задачи в очередь на выполнение</param>
    /// <param name="priority">Приоритет выполнения фоновой задачи</param>
    /// <returns></returns>
    public Task<string> ScheduleAsync<TJob>(TJob job, TimeSpan delay, BackgroundJobPriority? priority = default)
        where TJob : IBackgroundJob;

    /// <summary>
    /// Ставит задачу в очередь на выполнение на заданное время
    /// </summary>
    /// <typeparam name="TJob">Тип асинхронной фоновой задачи</typeparam>
    /// <param name="job">Асинхронная фоновая задача</param>
    /// <param name="enqueueAt">Точное время, когда задача должна быть поставлена в очередь на выполнение</param>
    /// <param name="priority">Приоритет выполнения фоновой задачи</param>
    /// <returns></returns>
    public Task<string> ScheduleAsync<TJob>(TJob job, DateTimeOffset enqueueAt, BackgroundJobPriority? priority = default)
        where TJob : IBackgroundJob;

    /// <summary>
    /// Планирует периодическое выполнение фоновой задачи в соответствии с указанным CRON-выражением
    /// </summary>
    /// <typeparam name="TJob">Тип фоновой задачи, реализующей интерфейс <see cref="IBackgroundRecurringJob"/></typeparam>
    /// <param name="cronExpression">Строковое представление CRON-выражения</param>
    public Task<string> AddOrUpdateRecurringAsync<TJob>(string cronExpression)
        where TJob : IBackgroundRecurringJob;
}
