using Microsoft.EntityFrameworkCore;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;
using StockBrain.Infrastructure.Data;

namespace StockBrain.Infrastructure.Repositories;

public class ArticleRepository : Repository<Article>, IArticleRepository
{
    public ArticleRepository(StockBrainDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Article>> GetByStatusAsync(ArticleStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(a => a.Status == status).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Article>> GetByStockAsync(Guid stockId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(a => a.StockId == stockId).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Article>> SearchAsync(string keyword, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.Title.Contains(keyword) || (a.Content != null && a.Content.Contains(keyword)))
            .ToListAsync(cancellationToken);
    }
}
