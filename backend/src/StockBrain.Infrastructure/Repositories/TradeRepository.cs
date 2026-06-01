using Microsoft.EntityFrameworkCore;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;
using StockBrain.Infrastructure.Data;

namespace StockBrain.Infrastructure.Repositories;

public class TradeRepository : Repository<Trade>, ITradeRepository
{
    public TradeRepository(StockBrainDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Trade>> GetByStockAsync(Guid stockId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(t => t.StockId == stockId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Trade>> GetByDateRangeAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(t => t.TradeDate >= start && t.TradeDate <= end).ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalProfitAsync(CancellationToken cancellationToken = default)
    {
        var sells = await _dbSet
            .Where(t => t.Action == TradeAction.Sell)
            .SumAsync(t => t.Price * t.Quantity, cancellationToken);

        var buys = await _dbSet
            .Where(t => t.Action == TradeAction.Buy)
            .SumAsync(t => t.Price * t.Quantity, cancellationToken);

        return sells - buys;
    }
}
