using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockBrain.Domain.Repositories;
using StockBrain.Infrastructure.Data;
using StockBrain.Infrastructure.Repositories;

namespace StockBrain.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<StockBrainDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IStockRepository, StockRepository>();
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ITradeRepository, TradeRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }
}
