using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Modules.Registry.Domain.ValueObjects;

namespace LoyaltyNet.Modules.Registry.Domain.Repositories;

public interface IMccGroupRepository
{
    /// <summary>
    /// Проверка существования категории с указанным кодом
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>true если категория существует</returns>
    public Task<bool> ExistsByCodeAsync(MccGroupCode code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение категории по коду
    /// </summary>
    /// <param name="code">Код категории</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<MccGroup?> GetByCodeAsync(MccGroupCode code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавление категории
    /// </summary>
    /// <param name="group">Категория</param>
    /// <returns></returns>
    public void Add(MccGroup group);
}
