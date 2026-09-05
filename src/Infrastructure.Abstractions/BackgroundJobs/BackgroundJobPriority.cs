namespace LoyaltyNet.Infrastructure.BackgroundJobs.Abstractions;

/// <summary>
/// Определяет уровень приоритета выполнения фоновой задачи
/// </summary>
public enum BackgroundJobPriority
{
    /// <summary>
    /// Низкий приоритет
    /// </summary>
    Low,

    /// <summary>
    /// Обычный (средний) приоритет
    /// </summary>
    Normal,

    /// <summary>
    /// Высокий приоритет
    /// </summary>
    High
}
