using Microsoft.AspNetCore.Mvc;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;

namespace StockBrain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly IRepository<Tag> _repository;

    public TagsController(IRepository<Tag> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Tag>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Tag>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Tag>> Create([FromBody] Tag tag, CancellationToken cancellationToken)
    {
        var created = await _repository.AddAsync(tag, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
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
