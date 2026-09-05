using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LoyaltyNet.Modules.Registry.Domain.Entities;
using LoyaltyNet.Shared.Pagination;

namespace LoyaltyNet.Modules.Registry.Domain.Repositories;

public interface IMccQueryRepository
{
    /// <summary>
    /// Получение списка MCC
    /// </summary>
    /// <param name="searchQuery"></param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<IList<Mcc>> GetAllAsync(string? searchQuery = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение постраничного списка MCC
    /// </summary>
    /// <param name="pageIndex">Индекс страницы</param>
    /// <param name="pageSize">Размер страницы</param>
    /// <param name="searchQuery"></param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns></returns>
    public Task<IPagedList<Mcc>> GetPagedListAsync(int pageIndex, int pageSize, string? searchQuery = null, CancellationToken cancellationToken = default);
}
