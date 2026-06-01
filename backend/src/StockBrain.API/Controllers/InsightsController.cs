using Microsoft.AspNetCore.Mvc;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;

namespace StockBrain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InsightsController : ControllerBase
{
    private readonly IRepository<Insight> _repository;

    public InsightsController(IRepository<Insight> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Insight>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Insight>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Insight>> Create([FromBody] Insight insight, CancellationToken cancellationToken)
    {
        var created = await _repository.AddAsync(insight, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Insight insight, CancellationToken cancellationToken)
    {
        if (id != insight.Id) return BadRequest();
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null) return NotFound();

        existing.Title = insight.Title;
        existing.Thesis = insight.Thesis;
        existing.Confidence = insight.Confidence;
        existing.Status = insight.Status;
        existing.Verification = insight.Verification;
        existing.VerificationNotes = insight.VerificationNotes;
        existing.StockId = insight.StockId;
        existing.ArticleId = insight.ArticleId;

        await _repository.UpdateAsync(existing, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item == null) return NotFound();
        await _repository.DeleteAsync(item, cancellationToken);
        return NoContent();
    }
}
