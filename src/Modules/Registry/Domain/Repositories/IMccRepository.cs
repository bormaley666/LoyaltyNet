using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Domain.Repositories;

public interface IMccRepository
{
    /// <summary>
    /// Проверка на существование MCC
    /// </summary>
    /// <param name="code">Код</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<bool> ExistsByCodeAsync(MccCode code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение MCC по коду
    /// </summary>
    /// <param name="code">Код</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<Mcc?> GetByCodeAsync(MccCode code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавление MCC
    /// </summary>
    /// <param name="mcc">MCC</param>
    /// <returns></returns>
    public void Add(Mcc mcc);

    /// <summary>
    /// Добавление списка MCC
    /// </summary>
    /// <param name="mcc">MCC</param>
    /// <returns></returns>
    public void AddRange(IEnumerable<Mcc> mcc);
}
