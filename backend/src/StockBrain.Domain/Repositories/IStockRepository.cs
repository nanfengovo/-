using StockBrain.Domain.Entities;

namespace StockBrain.Domain.Repositories;

public interface IStockRepository : IRepository<Stock>
{
    Task<Stock?> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Stock>> GetBySectorAsync(string sector, CancellationToken cancellationToken = default);
}
