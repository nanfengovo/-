using System.Net.Http.Json;
using System.Text.Json;
using StockBrain.Desktop.Models;

namespace StockBrain.Desktop.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5000") };
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public async Task<List<Stock>> GetStocksAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/stocks");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Stock>>(json, _jsonOptions) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<Article>> GetArticlesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/articles");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Article>>(json, _jsonOptions) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<Insight>> GetInsightsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/insights");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Insight>>(json, _jsonOptions) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<Trade>> GetTradesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/trades");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Trade>>(json, _jsonOptions) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<Note>> GetNotesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/notes");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Note>>(json, _jsonOptions) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<Tag>> GetTagsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Tag>>(json, _jsonOptions) ?? new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<Stock?> CreateStockAsync(Stock stock)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/stocks", stock, _jsonOptions);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Stock>(_jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public async Task<Article?> CreateArticleAsync(Article article)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/articles", article, _jsonOptions);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Article>(_jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public async Task<Insight?> CreateInsightAsync(Insight insight)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/insights", insight, _jsonOptions);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Insight>(_jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public async Task<Trade?> CreateTradeAsync(Trade trade)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/trades", trade, _jsonOptions);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Trade>(_jsonOptions);
        }
        catch
        {
            return null;
        }
    }
}
