using Microsoft.AspNetCore.Mvc;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;

namespace StockBrain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly IRepository<Note> _repository;

    public NotesController(IRepository<Note> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Note>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Note>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Note>> Create([FromBody] Note note, CancellationToken cancellationToken)
    {
        var created = await _repository.AddAsync(note, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Note note, CancellationToken cancellationToken)
    {
        if (id != note.Id) return BadRequest();
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null) return NotFound();

        existing.Title = note.Title;
        existing.Content = note.Content;
        existing.Directory = note.Directory;
        existing.IsPinned = note.IsPinned;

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
