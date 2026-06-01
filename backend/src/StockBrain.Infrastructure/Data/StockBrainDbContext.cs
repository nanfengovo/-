using Microsoft.EntityFrameworkCore;
using StockBrain.Domain.Entities;

namespace StockBrain.Infrastructure.Data;

public class StockBrainDbContext : DbContext
{
    public StockBrainDbContext(DbContextOptions<StockBrainDbContext> options) : base(options)
    {
    }

    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<Article> Articles => Set<Article>();
    public DbSet<Insight> Insights => Set<Insight>();
    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<WatchList> WatchLists => Set<WatchList>();
    public DbSet<EntityLink> EntityLinks => Set<EntityLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Ticker).IsUnique();
            entity.Property(e => e.Ticker).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Stock)
                .WithMany(s => s.Articles)
                .HasForeignKey(e => e.StockId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Tags)
                .WithMany(t => t.Articles);
        });

        modelBuilder.Entity<Insight>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.HasOne(e => e.Stock)
                .WithMany(s => s.Insights)
                .HasForeignKey(e => e.StockId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Article)
                .WithMany(a => a.Insights)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Tags)
                .WithMany(t => t.Insights);
        });

        modelBuilder.Entity<Trade>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price).HasPrecision(18, 4);
            entity.HasOne(e => e.Stock)
                .WithMany(s => s.Trades)
                .HasForeignKey(e => e.StockId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Insight)
                .WithMany(i => i.Trades)
                .HasForeignKey(e => e.InsightId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Tags)
                .WithMany(t => t.Trades);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.Parent)
                .WithMany(t => t.Children)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);

            entity.HasMany(e => e.Tags)
                .WithMany(t => t.Notes);
        });

        modelBuilder.Entity<WatchList>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Stock)
                .WithMany(s => s.WatchLists)
                .HasForeignKey(e => e.StockId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EntityLink>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SourceType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TargetType).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => new { e.SourceType, e.SourceId, e.TargetType, e.TargetId });
        });
    }
}
