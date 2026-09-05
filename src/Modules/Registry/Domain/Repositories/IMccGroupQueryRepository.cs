using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Domain.Repositories;

public interface IMccGroupQueryRepository
{
    /// <summary>
    /// Получение категории по коду
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <param name="validAt">Момент времени</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<MccGroup?> GetByCodeAsync(MccGroupCode code, DateTimeOffset? validAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение списка категорий
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<IList<MccGroup>> GetAllAsync(CancellationToken cancellationToken = default);
}
