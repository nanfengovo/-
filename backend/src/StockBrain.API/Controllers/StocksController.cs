using Microsoft.AspNetCore.Mvc;
using StockBrain.Domain.Entities;
using StockBrain.Domain.Repositories;

namespace StockBrain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StocksController : ControllerBase
{
    private readonly IStockRepository _stockRepository;

    public StocksController(IStockRepository stockRepository)
    {
        _stockRepository = stockRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Stock>>> GetAll(CancellationToken cancellationToken)
    {
        var stocks = await _stockRepository.GetAllAsync(cancellationToken);
        return Ok(stocks);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Stock>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdAsync(id, cancellationToken);
        if (stock == null) return NotFound();
        return Ok(stock);
    }

    [HttpGet("ticker/{ticker}")]
    public async Task<ActionResult<Stock>> GetByTicker(string ticker, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByTickerAsync(ticker, cancellationToken);
        if (stock == null) return NotFound();
        return Ok(stock);
    }

    [HttpPost]
    public async Task<ActionResult<Stock>> Create([FromBody] Stock stock, CancellationToken cancellationToken)
    {
        var created = await _stockRepository.AddAsync(stock, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Stock stock, CancellationToken cancellationToken)
    {
        if (id != stock.Id) return BadRequest();

        var existing = await _stockRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null) return NotFound();

        existing.Ticker = stock.Ticker;
        existing.Name = stock.Name;
        existing.Sector = stock.Sector;
        existing.Industry = stock.Industry;
        existing.Exchange = stock.Exchange;
        existing.Currency = stock.Currency;

        await _stockRepository.UpdateAsync(existing, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdAsync(id, cancellationToken);
        if (stock == null) return NotFound();

        await _stockRepository.DeleteAsync(stock, cancellationToken);
        return NoContent();
    }
}
