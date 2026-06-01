using Microsoft.AspNetCore.Mvc;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;

namespace StockBrain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IArticleRepository _articleRepository;

    public ArticlesController(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Article>>> GetAll(CancellationToken cancellationToken)
    {
        var articles = await _articleRepository.GetAllAsync(cancellationToken);
        return Ok(articles);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Article>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetByIdAsync(id, cancellationToken);
        if (article == null) return NotFound();
        return Ok(article);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IReadOnlyList<Article>>> GetByStatus(ArticleStatus status, CancellationToken cancellationToken)
    {
        var articles = await _articleRepository.GetByStatusAsync(status, cancellationToken);
        return Ok(articles);
    }

    [HttpGet("stock/{stockId:guid}")]
    public async Task<ActionResult<IReadOnlyList<Article>>> GetByStock(Guid stockId, CancellationToken cancellationToken)
    {
        var articles = await _articleRepository.GetByStockAsync(stockId, cancellationToken);
        return Ok(articles);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<Article>>> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        var articles = await _articleRepository.SearchAsync(keyword, cancellationToken);
        return Ok(articles);
    }

    [HttpPost]
    public async Task<ActionResult<Article>> Create([FromBody] Article article, CancellationToken cancellationToken)
    {
        var created = await _articleRepository.AddAsync(article, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Article article, CancellationToken cancellationToken)
    {
        if (id != article.Id) return BadRequest();

        var existing = await _articleRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null) return NotFound();

        existing.Title = article.Title;
        existing.Content = article.Content;
        existing.Summary = article.Summary;
        existing.Url = article.Url;
        existing.Source = article.Source;
        existing.Type = article.Type;
        existing.Status = article.Status;
        existing.StockId = article.StockId;

        await _articleRepository.UpdateAsync(existing, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var article = await _articleRepository.GetByIdAsync(id, cancellationToken);
        if (article == null) return NotFound();

        await _articleRepository.DeleteAsync(article, cancellationToken);
        return NoContent();
    }
}
