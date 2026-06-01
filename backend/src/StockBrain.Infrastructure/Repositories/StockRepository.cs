using Microsoft.EntityFrameworkCore;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;
using StockBrain.Infrastructure.Data;

namespace StockBrain.Infrastructure.Repositories;

public class StockRepository : Repository<Stock>, IStockRepository
{
    public StockRepository(StockBrainDbContext context) : base(context)
    {
    }

    public async Task<Stock?> GetByTickerAsync(string ticker, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(s => s.Ticker == ticker, cancellationToken);
    }

    public async Task<IReadOnlyList<Stock>> GetBySectorAsync(string sector, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(s => s.Sector == sector).ToListAsync(cancellationToken);
    }
}
