using StockBrain.Domain.Entities;

namespace StockBrain.Domain.Repositories;

public interface ITradeRepository : IRepository<Trade>
{
    Task<IReadOnlyList<Trade>> GetByStockAsync(Guid stockId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Trade>> GetByDateRangeAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default);
    Task<decimal> GetTotalProfitAsync(CancellationToken cancellationToken = default);
}
