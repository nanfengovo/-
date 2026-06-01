using StockBrain.Domain.Entities;

namespace StockBrain.Domain.Repositories;

public interface IArticleRepository : IRepository<Article>
{
    Task<IReadOnlyList<Article>> GetByStatusAsync(ArticleStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Article>> GetByStockAsync(Guid stockId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Article>> SearchAsync(string keyword, CancellationToken cancellationToken = default);
}
