using Microsoft.EntityFrameworkCore;
using StockBrain.Domain.Entities;
using StockBrain.Infrastructure.Data;

namespace StockBrain.Infrastructure;

public static class SeedData
{
    public static async Task InitializeAsync(StockBrainDbContext context)
    {
        if (await context.Stocks.AnyAsync())
            return;

        var stocks = new List<Stock>
        {
            new Stock { Ticker = "NVDA", Name = "NVIDIA Corporation", Sector = "Technology", Industry = "Semiconductors", Exchange = "NASDAQ", Currency = "USD" },
            new Stock { Ticker = "QQQ", Name = "Invesco QQQ Trust", Sector = "ETF", Industry = "Technology", Exchange = "NASDAQ", Currency = "USD" },
            new Stock { Ticker = "SPY", Name = "SPDR S&P 500 ETF Trust", Sector = "ETF", Industry = "Broad Market", Exchange = "NYSE", Currency = "USD" },
            new Stock { Ticker = "META", Name = "Meta Platforms Inc", Sector = "Technology", Industry = "Social Media", Exchange = "NASDAQ", Currency = "USD" },
            new Stock { Ticker = "AAPL", Name = "Apple Inc", Sector = "Technology", Industry = "Consumer Electronics", Exchange = "NASDAQ", Currency = "USD" },
            new Stock { Ticker = "TSLA", Name = "Tesla Inc", Sector = "Technology", Industry = "Electric Vehicles", Exchange = "NASDAQ", Currency = "USD" },
        };

        await context.Stocks.AddRangeAsync(stocks);
        await context.SaveChangesAsync();

        var articles = new List<Article>
        {
            new Article { Title = "NVDA 财报分析：AI 需求持续增长", Content = "NVIDIA 最新财报显示，数据中心收入同比增长 200%，AI 芯片需求远超预期。管理层表示，AI 基础设施建设才刚刚开始。", Summary = "NVDA 财报超预期，AI 需求强劲", Source = "雪球", Type = ArticleType.Article, Status = ArticleStatus.Read, StockId = stocks[0].Id },
            new Article { Title = "2024 年 ETF 投资策略", Content = "在高利率环境下，建议配置科技 ETF（QQQ）和宽基 ETF（SPY），分散风险的同时把握 AI 机遇。", Summary = "ETF 配置建议", Source = "Bloomberg", Type = ArticleType.Report, Status = ArticleStatus.Unread },
            new Article { Title = "LEAPS 期权入门指南", Content = "LEAPS（长期期权）是一种到期时间超过一年的期权策略，适合长期看涨投资者。本文介绍如何选择 LEAPS 和风险管理。", Summary = "LEAPS 策略详解", Source = "YouTube", Type = ArticleType.Video, Status = ArticleStatus.Favorite },
            new Article { Title = "半导体行业深度研究", Content = "半导体行业正处于 AI 驱动的超级周期中。台积电、英伟达、AMD 等公司将持续受益于 AI 芯片需求增长。", Summary = "半导体行业分析", Source = "中信证券", Type = ArticleType.Report, Status = ArticleStatus.Unread },
            new Article { Title = "Meta 广告业务分析", Content = "Meta 的广告业务在 AI 推荐算法的加持下持续增长，Reels 货币化进展顺利。预计未来几个季度将保持双位数增长。", Summary = "META 广告业务前景", Source = "Seeking Alpha", Type = ArticleType.Article, Status = ArticleStatus.Read, StockId = stocks[3].Id },
        };

        await context.Articles.AddRangeAsync(articles);
        await context.SaveChangesAsync();

        var insights = new List<Insight>
        {
            new Insight { Title = "AI 需求将持续增长 3-5 年", Thesis = "随着大模型的发展，对算力的需求将持续增长，NVDA 作为 GPU 龙头将直接受益。预计未来 3-5 年 AI 芯片市场 CAGR 超过 30%。", Confidence = 85, Status = InsightStatus.Verified, Verification = InsightVerification.Correct, StockId = stocks[0].Id, ArticleId = articles[0].Id },
            new Insight { Title = "QQQ 年底目标价 $520", Thesis = "科技股估值合理，AI 概念持续发酵，预计 QQQ 将继续上涨。当前价格 $485，上涨空间约 7%。", Confidence = 70, Status = InsightStatus.Pending, StockId = stocks[1].Id },
            new Insight { Title = "META 广告收入将超预期", Thesis = "Reels 货币化顺利，AI 推荐算法提升用户粘性。预计 Q2 广告收入同比增长 20% 以上。", Confidence = 60, Status = InsightStatus.Verified, Verification = InsightVerification.PartiallyCorrect, StockId = stocks[3].Id, ArticleId = articles[4].Id },
            new Insight { Title = "半导体周期见底回升", Thesis = "库存周期见底，AI 需求拉动，半导体行业将进入新一轮上升周期。重点关注 TSM、NVDA、AMD。", Confidence = 75, Status = InsightStatus.Pending },
        };

        await context.Insights.AddRangeAsync(insights);
        await context.SaveChangesAsync();

        var trades = new List<Trade>
        {
            new Trade { Action = TradeAction.Buy, Price = 185.50m, Quantity = 10, Reason = "估值便宜，长期看好", Execution = TradeExecution.OnPlan, TradeDate = DateTime.Parse("2024-01-15"), StockId = stocks[1].Id, InsightId = insights[1].Id },
            new Trade { Action = TradeAction.Buy, Price = 120.00m, Quantity = 5, Reason = "AI 需求持续增长", Execution = TradeExecution.OnPlan, TradeDate = DateTime.Parse("2024-01-10"), StockId = stocks[0].Id, InsightId = insights[0].Id },
            new Trade { Action = TradeAction.Sell, Price = 520.00m, Quantity = 3, Reason = "达到目标价格", Execution = TradeExecution.OnPlan, TradeDate = DateTime.Parse("2024-01-05"), StockId = stocks[3].Id },
            new Trade { Action = TradeAction.Buy, Price = 485.00m, Quantity = 8, Reason = "SPY 回调买入", Execution = TradeExecution.OnPlan, TradeDate = DateTime.Parse("2024-01-20"), StockId = stocks[2].Id },
        };

        await context.Trades.AddRangeAsync(trades);
        await context.SaveChangesAsync();

        var tags = new List<Tag>
        {
            new Tag { Name = "AI", Color = "#3B82F6", Icon = "🤖" },
            new Tag { Name = "ETF", Color = "#10B981", Icon = "📊" },
            new Tag { Name = "LEAPS", Color = "#8B5CF6", Icon = "📈" },
            new Tag { Name = "半导体", Color = "#F59E0B", Icon = "💾" },
            new Tag { Name = "财报", Color = "#EF4444", Icon = "📋" },
            new Tag { Name = "长期投资", Color = "#06B6D4", Icon = "⏳" },
        };

        await context.Tags.AddRangeAsync(tags);
        await context.SaveChangesAsync();

        var notes = new List<Note>
        {
            new Note { Title = "LEAPS 策略笔记", Content = "LEAPS（Long-term Equity Anticipation Securities）是一种长期期权策略。\n\n## 核心要点\n- 到期时间 > 1 年\n- 适合长期看涨\n- 时间衰减较慢\n\n## 风险管理\n- 不超过总仓位 10%\n- 选择流动性好的标的", Directory = "期权策略", IsPinned = true },
            new Note { Title = "AI 产业链研究", Content = "AI 产业链可分为：\n\n1. **芯片层**：NVDA, AMD, TSM\n2. **云平台**：AWS, Azure, GCP\n3. **应用层**：ChatGPT, Copilot\n4. **终端**：Apple, Samsung\n\n重点关注芯片层和应用层。", Directory = "行业研究", IsPinned = true },
            new Note { Title = "2024 投资目标", Content = "## 目标\n- 年化收益 15%\n- 最大回撤 < 10%\n\n## 策略\n- 核心仓位：QQQ (40%)\n- 卫星仓位：个股 (30%)\n- 现金：30%\n\n## 重点关注\n- AI 概念\n- 半导体\n- 新能源", Directory = "投资计划", IsPinned = false },
        };

        await context.Notes.AddRangeAsync(notes);
        await context.SaveChangesAsync();

        var watchLists = new List<WatchList>
        {
            new WatchList { StockId = stocks[0].Id, TargetPrice = 150.00m, Reason = "AI 龙头，长期看好", AlertEnabled = true },
            new WatchList { StockId = stocks[1].Id, TargetPrice = 500.00m, Reason = "科技 ETF，核心配置", AlertEnabled = true },
            new WatchList { StockId = stocks[3].Id, TargetPrice = 550.00m, Reason = "广告业务复苏", AlertEnabled = false },
        };

        await context.WatchLists.AddRangeAsync(watchLists);
        await context.SaveChangesAsync();
    }
}
